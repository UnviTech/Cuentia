using AutoMapper;

using Cuentia.Application.Interfaces;
using Cuentia.Domain.Exceptions;
using Cuentia.Domain.Models;
using Cuentia.Infrastructure;
using Cuentia.Shared;
using Cuentia.Shared.DTOs.ExpensesGroup;
using Cuentia.Shared.Enums;
using Cuentia.Shared.Resources;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Cuentia.Application.Services;

public class GroupMemberService : IGroupMemberService
{
    #region Fields & Dependencies
    private readonly CuentiaDbContext _context;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUser;
    private readonly IGroupAccessService _groups;
    private readonly ISettlementService _settlements;
    private readonly IRemovalService _removal;
    private readonly UserManager<User> _userManager;
    private readonly ILogger<GroupMemberService> _logger;
    #endregion

    #region Constructors
    public GroupMemberService(CuentiaDbContext context, IMapper mapper, ICurrentUserService currentUser, IGroupAccessService groups, ISettlementService settlements, IRemovalService removal, UserManager<User> userManager, ILogger<GroupMemberService> logger)
    {
        _context = context;
        _mapper = mapper;
        _currentUser = currentUser;
        _groups = groups;
        _settlements = settlements;
        _removal = removal;
        _userManager = userManager;
        _logger = logger;
    }
    #endregion

    #region Public Methods
    public async Task<IEnumerable<GroupInvitationReadDto>> GetInvitations()
        => await _context.GroupMembers
            .AsNoTracking()
            .Where(x => x.UserID == _currentUser.ID && x.Status == GroupMemberStatus.Invited)
            .OrderBy(x => x.ExpensesGroup!.Name)
            .Select(x => new GroupInvitationReadDto
            {
                ExpensesGroupID = x.ExpensesGroupID,
                GroupName = x.ExpensesGroup!.Name,
                InvitedBy = x.ExpensesGroup.Owner!.UserName!
            })
            .ToListAsync();

    public async Task<GroupMemberReadDto> Invite(int groupID, GroupInviteDto dto)
    {
        await _groups.EnsureMember(groupID);

        // bloquea el grupo hasta el final: dos invitaciones a la vez no pueden superar el máximo
        await using var transaction = await _context.Database.BeginTransactionAsync();
        await _groups.Lock(groupID);

        if (!await IsOwner(groupID))
            throw new ForbiddenException("Only the owner can invite people.", Texts.GroupOnlyOwner);

        var user = await _userManager.FindByEmailAsync(dto.Email.Trim())
            ?? throw new NotFoundException("The invited user does not exist.", Texts.UserEmailNotFound);

        var members = await _context.GroupMembers.Where(x => x.ExpensesGroupID == groupID).ToListAsync();
        var member = members.Find(x => x.UserID == user.Id);

        if (member is not null && member.Status != GroupMemberStatus.Left)
            throw new BadRequestException("The user is already a member or has a pending invitation.", Texts.GroupAlreadyMember);
        if (members.Count(x => x.Status != GroupMemberStatus.Left) >= GroupLimits.MaxMembers)
            throw new BadRequestException("The group is full.", string.Format(Texts.GroupFull, GroupLimits.MaxMembers));

        if (member is null)
        {
            member = new GroupMember { ExpensesGroupID = groupID, UserID = user.Id };
            _context.GroupMembers.Add(member);
        }
        member.User = user;
        member.Status = GroupMemberStatus.Invited;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        _logger.LogInformation("Invited user {UserId} to group {GroupId}", user.Id, groupID);

        return _mapper.Map<GroupMemberReadDto>(member);
    }

    public async Task Join(int groupID)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        await _groups.Lock(groupID);

        var member = await _context.GroupMembers
            .Include(x => x.ExpensesGroup)
            .FirstOrDefaultAsync(x => x.ExpensesGroupID == groupID && x.UserID == _currentUser.ID && x.Status == GroupMemberStatus.Invited)
            ?? throw new NotFoundException($"There is no pending invitation to group {groupID}.", Texts.GroupInvitationNotFound);

        member.Status = GroupMemberStatus.Active;
        member.JoinedAt ??= DateTime.UtcNow;

        // si entretanto se fueron todos, el grupo necesita a alguien que lo lleve
        if (!(await _groups.ActiveMembers(groupID)).Contains(member.ExpensesGroup!.OwnerID))
            member.ExpensesGroup.OwnerID = member.UserID;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        _logger.LogInformation("User {UserId} joined group {GroupId}", _currentUser.ID, groupID);
    }

    public async Task Remove(int groupID, int userID)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        // hasta que acabe no se puede apuntar en el grupo ningún gasto que cambie su saldo
        await _groups.Lock(groupID);

        var isSelf = userID == _currentUser.ID;
        if (!isSelf)
            await _groups.EnsureMember(groupID);

        var member = await _context.GroupMembers
            .Include(x => x.ExpensesGroup)
            .FirstOrDefaultAsync(x => x.ExpensesGroupID == groupID && x.UserID == userID && x.Status != GroupMemberStatus.Left)
            ?? throw new NotFoundException($"User {userID} is not in group {groupID}.", Texts.GroupPersonNotFound);

        if (!isSelf && (member.ExpensesGroup!.OwnerID != _currentUser.ID || member.Status != GroupMemberStatus.Invited))
            throw new ForbiddenException("Members can only be removed by themselves; the owner can withdraw invitations.", Texts.GroupOnlySelfLeaves);

        if (member.Status == GroupMemberStatus.Active)
        {
            await EnsureCanLeave(groupID, userID);
            await HandOver(member.ExpensesGroup!, userID);
        }

        // quien nunca entró no tiene nada que conservar
        if (member.JoinedAt is null)
            _context.GroupMembers.Remove(member);
        else
            member.Status = GroupMemberStatus.Left;

        await _context.SaveChangesAsync();
        await RemoveIfEmpty(groupID);
        await transaction.CommitAsync();

        _logger.LogInformation("User {UserId} is no longer in group {GroupId}. Requested by user {CurrentUserId}", userID, groupID, _currentUser.ID);
    }

    public async Task LeaveAll(int userID)
    {
        // siempre en el mismo orden, para que dos cambios no se bloqueen entre sí
        var groupIDs = await _context.GroupMembers
            .Where(x => x.UserID == userID)
            .OrderBy(x => x.ExpensesGroupID)
            .Select(x => x.ExpensesGroupID)
            .ToListAsync();

        foreach (var groupID in groupIDs)
        {
            await _groups.Lock(groupID);

            var member = await _context.GroupMembers
                .Include(x => x.ExpensesGroup)
                .FirstOrDefaultAsync(x => x.ExpensesGroupID == groupID && x.UserID == userID);
            if (member is null)
                continue;

            if (member.Status == GroupMemberStatus.Active)
            {
                if (!await IsSettled(groupID, userID))
                    throw new BadRequestException("The user has a balance to settle in a group.", Texts.UserDeleteBalance);
                await HandOver(member.ExpensesGroup!, userID);
            }

            if (member.JoinedAt is null)
                _context.GroupMembers.Remove(member);
            else
                member.Status = GroupMemberStatus.Left;

            await _context.SaveChangesAsync();
            await RemoveIfEmpty(groupID);
        }
    }
    #endregion

    #region Private Methods & Helpers
    private Task<bool> IsOwner(int groupID)
        => _context.ExpensesGroups.AnyAsync(x => x.ID == groupID && x.OwnerID == _currentUser.ID);

    /// <summary>
    /// Quien se va deja de ver el grupo: no puede quedar nada que dependa de esa persona.
    /// </summary>
    private async Task EnsureCanLeave(int groupID, int userID)
    {
        if (!await IsSettled(groupID, userID))
            throw new BadRequestException("The member has a balance to settle.", Texts.GroupLeaveBalance);

        // falta la transferencia de una de las dos personas. Quien eliminó su usuario ya no puede ponerla
        if (await _context.Settlements.AnyAsync(x => x.ExpensesGroupID == groupID && (x.PayerID == userID || x.PayeeID == userID)
            && ((x.Payer!.UserName != null && !x.Transfers.Any(t => t.UserID == x.PayerID))
                || (x.Payee!.UserName != null && !x.Transfers.Any(t => t.UserID == x.PayeeID)))))
            throw new BadRequestException("The member has unconfirmed settlements.", Texts.GroupLeaveUnconfirmed);

        if (await _context.PlannedExpenses.AnyAsync(x => x.ExpensesGroupID == groupID && x.UserID == userID))
            throw new BadRequestException("The member has planned expenses in the group.", Texts.GroupLeavePlanned);
    }

    /// <summary>
    /// Ni debe ni le deben, en ninguna moneda.
    /// </summary>
    private async Task<bool> IsSettled(int groupID, int userID)
    {
        var currencies = await _context.Expenses.Where(x => x.ExpensesGroupID == groupID).Select(x => x.CurrencyID)
            .Union(_context.Settlements.Where(x => x.ExpensesGroupID == groupID).Select(x => x.CurrencyID))
            .ToListAsync();
        foreach (var currencyID in currencies)
        {
            if ((await _settlements.GetNet(groupID, currencyID)).GetValueOrDefault(userID) != 0)
                return false;
        }
        return true;
    }

    /// <summary>
    /// Nadie más puede ver un grupo del que se han ido todos. Las invitaciones sin responder se van con él.
    /// </summary>
    private async Task RemoveIfEmpty(int groupID)
    {
        if ((await _groups.ActiveMembers(groupID)).Count > 0)
            return;

        await _removal.RemoveGroup(groupID);
        _logger.LogInformation("Deleted group {GroupId}: nobody is left in it", groupID);
    }

    /// <summary>
    /// Si se va quien lleva el grupo, pasa a llevarlo la persona que más tiempo lleva en él.
    /// </summary>
    private async Task HandOver(ExpensesGroup group, int userID)
    {
        if (group.OwnerID != userID)
            return;

        var next = await _context.GroupMembers
            .Where(x => x.ExpensesGroupID == group.ID && x.Status == GroupMemberStatus.Active && x.UserID != userID)
            .OrderBy(x => x.JoinedAt).ThenBy(x => x.ID)
            .FirstOrDefaultAsync();
        if (next is not null)
            group.OwnerID = next.UserID;
    }
    #endregion
}
