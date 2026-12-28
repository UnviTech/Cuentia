using Cuentia.Shared.DTOs.User;
using Cuentia.Application.Interfaces;
using Cuentia.Domain.Constants;
using Cuentia.Domain.Exceptions;
using Cuentia.Domain.Models;
using Cuentia.Infrastructure;

using AutoMapper;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Cuentia.Application.Services;

public class UserService : IUserService
{
    #region Fields & Dependencies
    private readonly IMapper _mapper;
    private readonly UserManager<User> _userManager;
    private readonly ICurrentUserService _currentUser;
    private readonly CuentiaDbContext _context;
    private readonly ILogger<UserService> _logger;
    #endregion

    #region Constructors
    public UserService(IMapper mapper, UserManager<User> userManager, ICurrentUserService currentUser, CuentiaDbContext context, ILogger<UserService> logger)
    {
        _mapper = mapper;
        _userManager = userManager;
        _currentUser = currentUser;
        _context = context;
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
            LanguageID = u.LanguageID,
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
            .Include(x => x.Language)
            .Include(x => x.Accounts)
            .Include(x => x.Expenses)
            .AsSplitQuery()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == ID)
            ?? throw new NotFoundException($"User with ID {ID} not found.");

        return _mapper.Map<UserReadWithRelationsDto>(user);
    }

    public async Task<UserReadDto> GetOne(int ID)
    {
        EnsureCurrentUserOrAdmin(ID);

        var user = await _userManager.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == ID)
            ?? throw new NotFoundException($"User with ID {ID} not found.");

        return _mapper.Map<UserReadDto>(user);
    }

    public async Task<UserReadDto> GetByEmail(string email)
    {
        var user = await _userManager.FindByEmailAsync(email)
            ?? throw new NotFoundException("User not found.");

        return _mapper.Map<UserReadDto>(user);
    }

    public async Task<UserWithRoleReadDto> GetCurrentUser()
    {
        var user = await _userManager.FindByIdAsync(_currentUser.ID.ToString())
            ?? throw new NotFoundException($"User with ID {_currentUser.ID} not found.");

        var isAdmin = await _userManager.IsInRoleAsync(user, AppRoles.Admin);

        return new UserWithRoleReadDto
        {
            ID = user.Id,
            UserName = user.UserName ?? "",
            Email = user.Email ?? "",
            LanguageID = user.LanguageID,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt,
            IsAdmin = isAdmin
        };
    }

    public async Task<UserReadDto> Create(UserCreateDto dto)
    {
        var existing = await _userManager.FindByEmailAsync(dto.Email);

        if (existing != null)
            throw new BadRequestException("User with the same email already exists.");


        var user = new User
        {
            UserName = dto.UserName,
            Email = dto.Email
        };

        // sin idioma indicado se mantiene el idioma por defecto del modelo
        if (dto.LanguageID != 0)
        {
            var languageExists = await _context.Languages.AnyAsync(x => x.ID == dto.LanguageID);
            if (!languageExists) throw new NotFoundException($"Language with ID {dto.LanguageID} not found.");

            user.LanguageID = dto.LanguageID;
        }

        var result = await _userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
        {
            // Identity explica qué falla (contraseña débil, nombre de usuario repetido...)
            var errors = string.Join(" ", result.Errors.Select(x => x.Description));
            _logger.LogWarning("Failed to create user: {Errors}", errors);
            throw new BadRequestException($"Failed to create user. {errors}");
        }

        _logger.LogInformation("Created user with ID {Id}", user.Id);

        return _mapper.Map<UserReadDto>(user);
    }

    public async Task Delete(int ID)
    {
        EnsureCurrentUserOrAdmin(ID);

        var user = await _userManager.FindByIdAsync(ID.ToString())
            ?? throw new NotFoundException($"User with ID {ID} not found.");

        var result = await _userManager.DeleteAsync(user);

        if (!result.Succeeded)
        {
            _logger.LogError("Failed to delete user with ID {Id}: {Errors}", ID, result.Errors);
            throw new BadRequestException("Failed to delete user");
        }

        _logger.LogInformation("Deleted user with ID {Id}", ID);
    }

    public async Task UpdateLanguage(int ID, int languageID)
    {
        EnsureCurrentUser(ID);

        var user = await _userManager.FindByIdAsync(ID.ToString())
            ?? throw new NotFoundException($"User with ID {ID} not found");

        var languageExists = await _context.Languages.AnyAsync(x => x.ID == languageID);
        if (!languageExists) throw new NotFoundException($"Language with ID {languageID} not found.");

        user.LanguageID = languageID;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            _logger.LogError("Failed to update language for user {Id}: {Errors}", ID, result.Errors);
            throw new BadRequestException($"Error updating language");
        }

        _logger.LogInformation("Updated language for user {Id} to {LanguageId}", ID, languageID);
    }

    public async Task SetAdminRole(int userID)
    {
        var user = await _userManager.FindByIdAsync(userID.ToString())
            ?? throw new NotFoundException($"User with ID {userID} not found.");

        if (await _userManager.IsInRoleAsync(user, AppRoles.Admin))
            return;

        await _userManager.AddToRoleAsync(user, AppRoles.Admin);
        _logger.LogInformation("{AdminID} granted admin role to user {UserID}", _currentUser.ID, userID);
    }

    public async Task RemoveAdminRole(int userID)
    {
        EnsureNotCurrentUser(userID);

        var user = await _userManager.FindByIdAsync(userID.ToString())
            ?? throw new NotFoundException($"User with ID {userID} not found.");

        if (!await _userManager.IsInRoleAsync(user, AppRoles.Admin))
            return;

        await _userManager.RemoveFromRoleAsync(user, AppRoles.Admin);
        _logger.LogInformation("{AdminID} removed admin role from user {UserID}", _currentUser.ID, userID);
    }
    #endregion

    #region Private Methods & Helpers
    private void EnsureCurrentUser(int ID)
    {
        if (ID != _currentUser.ID)
            throw new ForbiddenException("You can only access your own user.");
    }

    private void EnsureCurrentUserOrAdmin(int ID)
    {
        if (!_currentUser.IsAdmin)
            EnsureCurrentUser(ID);
    }

    private void EnsureNotCurrentUser(int ID)
    {
        if (ID == _currentUser.ID)
            throw new BadRequestException("You cannot change your own role.");
    }
    #endregion
}
