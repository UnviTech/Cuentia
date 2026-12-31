using AutoMapper;

using Cuentia.Application.Interfaces;
using Cuentia.Domain.Constants;
using Cuentia.Domain.Exceptions;
using Cuentia.Domain.Models;
using Cuentia.Infrastructure;
using Cuentia.Shared.DTOs.User;
using Cuentia.Shared.Resources;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Cuentia.Application.Services;

public class UserService : IUserService
{
    #region Fields & Dependencies
    private readonly CuentiaDbContext _context;
    private readonly IMapper _mapper;
    private readonly UserManager<User> _userManager;
    private readonly ICurrentUserService _currentUser;
    private readonly ILogger<UserService> _logger;
    #endregion

    #region Constructors
    public UserService(CuentiaDbContext context, IMapper mapper, UserManager<User> userManager, ICurrentUserService currentUser, ILogger<UserService> logger)
    {
        _context = context;
        _mapper = mapper;
        _userManager = userManager;
        _currentUser = currentUser;
        _logger = logger;
    }
    #endregion

    #region Public Methods
    public async Task<IEnumerable<UserWithRoleReadDto>> GetAll()
    {
        var users = await _userManager.Users.AsNoTracking().ToListAsync();
        var roles = new Dictionary<string, bool>();

        foreach (var user in users)
        {
            roles[user.Id.ToString()] = await _userManager.IsInRoleAsync(user, AppRoles.Admin);
        }

        return users.Select(u => new UserWithRoleReadDto
        {
            ID = u.Id,
            UserName = u.UserName ?? "",
            Email = u.Email ?? "",
            CreatedAt = u.CreatedAt,
            UpdatedAt = u.UpdatedAt,
            IsAdmin = roles.TryGetValue(u.Id.ToString(), out var isAdmin) && isAdmin
        });
    }

    public async Task<UserReadWithRelationsDto> GetOneWithRelations(int ID)
    {
        // incluye cuentas y gastos: ni siquiera un administrador puede ver los de otra persona
        EnsureCurrentUser(ID);

        var user = await _userManager.Users
            .Include(x => x.Accounts)
            .Include(x => x.Expenses).ThenInclude(e => e.Shares)
            .AsSplitQuery()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == ID)
            ?? throw new NotFoundException($"User with ID {ID} not found.", Texts.UserNotFound);

        return _mapper.Map<UserReadWithRelationsDto>(user);
    }

    public async Task<UserReadDto> GetOne(int ID)
    {
        EnsureCurrentUserOrAdmin(ID);

        var user = await _userManager.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == ID)
            ?? throw new NotFoundException($"User with ID {ID} not found.", Texts.UserNotFound);

        return _mapper.Map<UserReadDto>(user);
    }

    public async Task<UserReadDto> GetByEmail(string email)
    {
        var user = await _userManager.FindByEmailAsync(email)
            ?? throw new NotFoundException("User not found.", Texts.UserEmailNotFound);

        return _mapper.Map<UserReadDto>(user);
    }

    public async Task<UserWithRoleReadDto> GetCurrentUser()
    {
        var user = await _userManager.FindByIdAsync(_currentUser.ID.ToString())
            ?? throw new NotFoundException($"User with ID {_currentUser.ID} not found.", Texts.UserNotFound);

        var isAdmin = await _userManager.IsInRoleAsync(user, AppRoles.Admin);

        return new UserWithRoleReadDto
        {
            ID = user.Id,
            UserName = user.UserName ?? "",
            Email = user.Email ?? "",
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt,
            IsAdmin = isAdmin
        };
    }

    public async Task<UserReadDto> Create(UserCreateDto dto)
    {
        var existing = await _userManager.FindByEmailAsync(dto.Email);

        if (existing != null)
            throw new BadRequestException("User with the same email already exists.", Texts.UserEmailExists);


        var user = new User
        {
            UserName = dto.UserName,
            Email = dto.Email
        };

        var result = await _userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
        {
            // Identity explica qué falla (contraseña débil, nombre de usuario repetido...)
            var errors = string.Join(" ", result.Errors.Select(x => x.Description));
            _logger.LogWarning("Failed to create user: {Errors}", errors);
            throw new BadRequestException($"Failed to create user. {errors}", TextOf(result.Errors));
        }

        _logger.LogInformation("Created user with ID {Id}", user.Id);

        return _mapper.Map<UserReadDto>(user);
    }

    public async Task Delete(int ID)
    {
        EnsureCurrentUserOrAdmin(ID);

        var user = await _userManager.FindByIdAsync(ID.ToString())
            ?? throw new NotFoundException($"User with ID {ID} not found.", Texts.UserNotFound);

        if (user.Id == _currentUser.ID && await _userManager.IsInRoleAsync(user, AppRoles.Admin))
            throw new BadRequestException("You cannot delete your own user.", Texts.OwnUserDelete);

        // una invitación que nunca aceptó no puede impedir que se elimine
        await using var transaction = await _context.Database.BeginTransactionAsync();
        await _context.GroupMembers.Where(x => x.UserID == ID && x.JoinedAt == null).ExecuteDeleteAsync();

        var result = await _userManager.DeleteAsync(user);

        if (!result.Succeeded)
        {
            _logger.LogError("Failed to delete user with ID {Id}: {Errors}", ID, result.Errors);
            throw new BadRequestException("Failed to delete user", Texts.UserDeleteFailed);
        }

        await transaction.CommitAsync();

        _logger.LogInformation("Deleted user with ID {Id}", ID);
    }

    public async Task SetAdminRole(int userID)
    {
        var user = await _userManager.FindByIdAsync(userID.ToString())
            ?? throw new NotFoundException($"User with ID {userID} not found.", Texts.UserNotFound);

        if (await _userManager.IsInRoleAsync(user, AppRoles.Admin))
            return;

        await _userManager.AddToRoleAsync(user, AppRoles.Admin);
        _logger.LogInformation("{AdminID} granted admin role to user {UserID}", _currentUser.ID, userID);
    }

    public async Task RemoveAdminRole(int userID)
    {
        EnsureNotCurrentUser(userID);

        var user = await _userManager.FindByIdAsync(userID.ToString())
            ?? throw new NotFoundException($"User with ID {userID} not found.", Texts.UserNotFound);

        if (!await _userManager.IsInRoleAsync(user, AppRoles.Admin))
            return;

        await _userManager.RemoveFromRoleAsync(user, AppRoles.Admin);
        _logger.LogInformation("{AdminID} removed admin role from user {UserID}", _currentUser.ID, userID);
    }
    #endregion

    #region Private Methods & Helpers
    /// <summary>
    /// Identity explica sus errores en inglés y uno a uno: se elige la frase por el código del primero.
    /// </summary>
    private static string TextOf(IEnumerable<IdentityError> errors) => errors.First().Code switch
    {
        nameof(IdentityErrorDescriber.DuplicateUserName) => Texts.UserNameTaken,
        nameof(IdentityErrorDescriber.InvalidUserName) => Texts.UserNameInvalid,
        nameof(IdentityErrorDescriber.DuplicateEmail) => Texts.UserEmailExists,
        var code when code.StartsWith("Password") => Texts.PasswordWeak,
        _ => Texts.InvalidData
    };

    private void EnsureCurrentUser(int ID)
    {
        if (ID != _currentUser.ID)
            throw new ForbiddenException("You can only access your own user.", Texts.UserNotYou);
    }

    private void EnsureCurrentUserOrAdmin(int ID)
    {
        if (!_currentUser.IsAdmin)
            EnsureCurrentUser(ID);
    }

    private void EnsureNotCurrentUser(int ID)
    {
        if (ID == _currentUser.ID)
            throw new BadRequestException("You cannot change your own role.", Texts.OwnRoleChange);
    }
    #endregion
}
