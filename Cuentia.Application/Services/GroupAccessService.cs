using Cuentia.Application.Interfaces;
using Cuentia.Domain.Exceptions;
using Cuentia.Infrastructure;
using Cuentia.Shared.Enums;
using Cuentia.Shared.Resources;

using Microsoft.EntityFrameworkCore;

namespace Cuentia.Application.Services;

public class GroupAccessService : IGroupAccessService
{
    #region Fields & Dependencies
    private readonly CuentiaDbContext _context;
    private readonly ICurrentUserService _currentUser;
    #endregion

    #region Constructors
    public GroupAccessService(CuentiaDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }
    #endregion

    #region Public Methods
    public async Task<bool> IsMember(int groupID)
    {
        var userID = _currentUser.ID;
        return await _context.GroupMembers.AnyAsync(x => x.ExpensesGroupID == groupID && x.UserID == userID && x.Status == GroupMemberStatus.Active);
    }

    public async Task EnsureMember(int groupID)
    {
        if (await IsMember(groupID))
            return;

        if (!await _context.ExpensesGroups.AnyAsync(x => x.ID == groupID))
            throw new NotFoundException($"Group with ID {groupID} not found.", Texts.GroupNotFound);

        throw new ForbiddenException("You are not a member of this group.", Texts.GroupNotMember);
    }

    public async Task<List<int>> ActiveMembers(int groupID)
        => await _context.GroupMembers
            .Where(x => x.ExpensesGroupID == groupID && x.Status == GroupMemberStatus.Active)
            .Select(x => x.UserID)
            .ToListAsync();

    public async Task Lock(int groupID)
        => await _context.ExpensesGroups
            .Where(x => x.ID == groupID)
            .ExecuteUpdateAsync(set => set.SetProperty(x => x.UpdatedAt, DateTime.UtcNow));
    #endregion
}
