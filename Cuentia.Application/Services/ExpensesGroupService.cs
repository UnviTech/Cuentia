using Cuentia.Shared.DTOs.ExpensesGroup;
using Cuentia.Application.Interfaces;
using Cuentia.Domain.Exceptions;
using Cuentia.Domain.Models;
using Cuentia.Infrastructure;
using Cuentia.Shared.Resources;

using AutoMapper;
using Microsoft.Extensions.Logging;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Cuentia.Application.Services;

public class ExpensesGroupService : IExpensesGroupService
{
    #region Fields & Dependencies
    private readonly CuentiaDbContext _context;
    private readonly IMapper _mapper;
    private readonly UserManager<User> _userManager;
    private readonly ICurrentUserService _currentUser;
    private readonly ILogger<ExpensesGroupService> _logger;
    #endregion

    #region Constructors
    public ExpensesGroupService(CuentiaDbContext context, IMapper mapper, UserManager<User> userManager, ICurrentUserService currentUser, ILogger<ExpensesGroupService> logger)
    {
        _context = context;
        _mapper = mapper;
        _userManager = userManager;
        _currentUser = currentUser;
        _logger = logger;
    }
    #endregion

    #region Public Methods
    public async Task<IEnumerable<ExpensesGroupReadDto>> GetAll()
        => _mapper.Map<IEnumerable<ExpensesGroupReadDto>>(await _context.ExpensesGroups.Where(x => x.OwnerID == _currentUser.ID || x.GuestID == _currentUser.ID).AsNoTracking().ToListAsync());

    public async Task<ExpensesGroupReadDto> GetOne(int ID)
    {
        var group = await _context.ExpensesGroups
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"Group with ID {ID} not found.", Texts.GroupNotFound);

        EnsureMember(group);

        return _mapper.Map<ExpensesGroupReadDto>(group);
    }

    public async Task<ExpensesGroupReadWithRelationsDto> GetOneWithRelations(int ID)
    {
        var group = await _context.ExpensesGroups
            .Include(x => x.Owner)
            .Include(x => x.Guest)
            .Include(x => x.Category)
            .Include(x => x.Expenses)
            .Include(x => x.Transfers)
            .Include(x => x.Settlements).ThenInclude(x => x.Transfers)
            .AsSplitQuery()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"Group with ID {ID} not found.", Texts.GroupNotFound);

        EnsureMember(group);

        return _mapper.Map<ExpensesGroupReadWithRelationsDto>(group);
    }

    public async Task<ExpensesGroupReadDto> Create(ExpensesGroupCreateDto dto)
    {
        if (dto.GuestID == _currentUser.ID)
            throw new BadRequestException("The guest must be a different user than the owner.", Texts.GroupGuestIsOwner);

        var categoryExists = await _context.Categories.AnyAsync(x => x.ID == dto.CategoryID);
        if (!categoryExists) throw new NotFoundException($"Category with ID {dto.CategoryID} not found.", Texts.CategoryNotFound);

        var guestExists = await _userManager.Users.AnyAsync(x => x.Id ==  dto.GuestID);
        if (!guestExists) throw new NotFoundException($"Guest with ID {dto.GuestID} not found.", Texts.UserNotFound);

        var group = _mapper.Map<ExpensesGroup>(dto);

        group.OwnerID = _currentUser.ID;
        _context.ExpensesGroups.Add(group);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created ExpensesGroup with ID {Id} owner {OwnerId}", group.ID, group.OwnerID);

        return _mapper.Map<ExpensesGroupReadDto>(group);
    }

    public async Task<ExpensesGroupReadDto> Update(int ID, ExpensesGroupUpdateDto dto)
    {
        var group = await _context.ExpensesGroups
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"Group with ID {ID} not found.", Texts.GroupNotFound);

        EnsureOwner(group);

        // los campos que no se envían conservan su valor
        group.Name = dto.Name ?? group.Name;
        group.Description = dto.Description ?? group.Description;
        group.CategoryID = dto.CategoryID ?? group.CategoryID;

        var categoryExists = await _context.Categories.AnyAsync(x => x.ID == group.CategoryID);
        if (!categoryExists) throw new NotFoundException($"Category with ID {group.CategoryID} not found.", Texts.CategoryNotFound);

        await _context.SaveChangesAsync();

        _logger.LogInformation("Updated ExpensesGroup with ID {Id}", ID);

        return _mapper.Map<ExpensesGroupReadDto>(group);
    }

    public async Task Delete(int ID)
    {
        var group = await _context.ExpensesGroups.FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"Group with ID {ID} not found.", Texts.GroupNotFound);

        EnsureOwner(group);

        _context.ExpensesGroups.Remove(group);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Deleted ExpensesGroup with ID {Id}", ID);
    }
    #endregion

    #region Private Methods & Helpers
    /// <summary>
    /// Propietario e invitado pueden consultar el grupo.
    /// </summary>
    private void EnsureMember(ExpensesGroup group)
    {
        if (group.OwnerID != _currentUser.ID && group.GuestID != _currentUser.ID)
            throw new ForbiddenException("You are not a member of this group.", Texts.GroupNotMember);
    }

    /// <summary>
    /// Solo el propietario puede modificar o eliminar el grupo.
    /// </summary>
    private void EnsureOwner(ExpensesGroup group)
    {
        if (group.OwnerID != _currentUser.ID)
            throw new ForbiddenException("Only the owner can manage this group.", Texts.GroupOnlyOwner);
    }
    #endregion
}
