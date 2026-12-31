using AutoMapper;

using Cuentia.Application.Interfaces;
using Cuentia.Domain.Exceptions;
using Cuentia.Domain.Models;
using Cuentia.Infrastructure;
using Cuentia.Shared.DTOs.ExpensesGroup;
using Cuentia.Shared.Enums;
using Cuentia.Shared.Resources;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Cuentia.Application.Services;

public class ExpensesGroupService : IExpensesGroupService
{
    #region Fields & Dependencies
    private readonly CuentiaDbContext _context;
    private readonly IMapper _mapper;
    private readonly UserManager<User> _userManager;
    private readonly ICurrentUserService _currentUser;
    private readonly IGroupAccessService _groups;
    private readonly ILogger<ExpensesGroupService> _logger;
    #endregion

    #region Constructors
    public ExpensesGroupService(CuentiaDbContext context, IMapper mapper, UserManager<User> userManager, ICurrentUserService currentUser, IGroupAccessService groups, ILogger<ExpensesGroupService> logger)
    {
        _context = context;
        _mapper = mapper;
        _userManager = userManager;
        _currentUser = currentUser;
        _groups = groups;
        _logger = logger;
    }
    #endregion

    #region Public Methods
    public async Task<IEnumerable<ExpensesGroupReadDto>> GetAll()
        => _mapper.Map<IEnumerable<ExpensesGroupReadDto>>(await _context.ExpensesGroups
            .Include(x => x.Members).ThenInclude(x => x.User)
            .Where(x => x.Members.Any(m => m.UserID == _currentUser.ID && m.Status == GroupMemberStatus.Active))
            .AsNoTracking()
            .ToListAsync());

    public async Task<ExpensesGroupReadDto> GetOne(int ID)
    {
        await _groups.EnsureMember(ID);

        var group = await _context.ExpensesGroups
            .Include(x => x.Members).ThenInclude(x => x.User)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"Group with ID {ID} not found.", Texts.GroupNotFound);

        return _mapper.Map<ExpensesGroupReadDto>(group);
    }

    public async Task<ExpensesGroupReadWithRelationsDto> GetOneWithRelations(int ID)
    {
        await _groups.EnsureMember(ID);

        var group = await _context.ExpensesGroups
            .Include(x => x.Owner)
            .Include(x => x.Guest)
            .Include(x => x.Category)
            .Include(x => x.Members).ThenInclude(x => x.User)
            .Include(x => x.Expenses).ThenInclude(x => x.Shares)
            .Include(x => x.Transfers)
            .Include(x => x.Settlements).ThenInclude(x => x.Transfers)
            .AsSplitQuery()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"Group with ID {ID} not found.", Texts.GroupNotFound);

        return _mapper.Map<ExpensesGroupReadWithRelationsDto>(group);
    }

    public async Task<ExpensesGroupReadDto> Create(ExpensesGroupCreateDto dto)
    {
        if (dto.GuestID == _currentUser.ID)
            throw new BadRequestException("The guest must be a different user than the owner.", Texts.GroupGuestIsOwner);

        var categoryExists = await _context.Categories.AnyAsync(x => x.ID == dto.CategoryID);
        if (!categoryExists) throw new NotFoundException($"Category with ID {dto.CategoryID} not found.", Texts.CategoryNotFound);

        var guestExists = await _userManager.Users.AnyAsync(x => x.Id == dto.GuestID);
        if (!guestExists) throw new NotFoundException($"Guest with ID {dto.GuestID} not found.", Texts.UserNotFound);

        var group = _mapper.Map<ExpensesGroup>(dto);

        group.OwnerID = _currentUser.ID;
        var now = DateTime.UtcNow;
        group.Members =
        [
            new GroupMember { UserID = group.OwnerID, Status = GroupMemberStatus.Active, JoinedAt = now },
            new GroupMember { UserID = group.GuestID, Status = GroupMemberStatus.Active, JoinedAt = now }
        ];
        _context.ExpensesGroups.Add(group);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created ExpensesGroup with ID {Id} owner {OwnerId}", group.ID, group.OwnerID);

        return await GetOne(group.ID);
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

        return await GetOne(ID);
    }

    public async Task Delete(int ID)
    {
        var group = await _context.ExpensesGroups
            .Include(x => x.Members)
            .FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"Group with ID {ID} not found.", Texts.GroupNotFound);

        EnsureOwner(group);

        _context.GroupMembers.RemoveRange(group.Members);
        _context.ExpensesGroups.Remove(group);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Deleted ExpensesGroup with ID {Id}", ID);
    }
    #endregion

    #region Private Methods & Helpers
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
