using Cuentia.Application.Interfaces;
using Cuentia.Domain.Exceptions;
using Cuentia.Domain.Models.Common;
using Cuentia.Infrastructure;
using Cuentia.Shared;
using Cuentia.Shared.DTOs.Common;
using Cuentia.Shared.Resources;

namespace Cuentia.Application.Services;

public class ShareService : IShareService
{
    #region Fields & Dependencies
    private readonly CuentiaDbContext _context;
    private readonly IGroupAccessService _groups;
    #endregion

    #region Constructors
    public ShareService(CuentiaDbContext context, IGroupAccessService groups)
    {
        _context = context;
        _groups = groups;
    }
    #endregion

    #region Public Methods
    public async Task<Dictionary<int, decimal>> Resolve(List<ShareDto>? requested, decimal amount, int payerID, int? expensesGroupID, IReadOnlyDictionary<int, decimal>? previous = null)
    {
        if (expensesGroupID is null)
            return [];

        if (requested is null && previous?.Count > 0)
            return ExpenseSplit.Rescale(previous, payerID, amount, payerID);

        var members = await _groups.ActiveMembers(expensesGroupID.Value);
        if (requested is null)
            return ExpenseSplit.Equal(amount, members, payerID);

        if (requested.DistinctBy(x => x.UserID).Count() != requested.Count)
            throw new BadRequestException("A member appears twice in the shares.", Texts.SharesInvalid);

        var shares = requested.Where(x => x.Amount > 0).ToDictionary(x => x.UserID, x => BalanceService.RoundToCents(x.Amount));
        // quien ya se fue sigue en los gastos en los que estaba
        if (shares.Keys.Except(members).Except(previous?.Keys ?? []).Any())
            throw new BadRequestException("The shares include someone who is not in the group.", Texts.SharesNotMember);
        if (requested.Exists(x => x.Amount < 0) || shares.Values.Sum() != amount)
            throw new BadRequestException("The shares do not add up to the amount.", Texts.SharesInvalid);

        return shares;
    }

    public async Task EnsureLeftUnaffected(int? expensesGroupID, IReadOnlyDictionary<int, decimal> previous, IReadOnlyDictionary<int, decimal> shares)
    {
        if (expensesGroupID is null)
            return;

        var members = await _groups.ActiveMembers(expensesGroupID.Value);
        if (previous.Any(x => !members.Contains(x.Key) && x.Value != shares.GetValueOrDefault(x.Key)))
            throw new BadRequestException("The change affects someone who has left the group.", Texts.SharesSomeoneLeft);
    }

    public void Apply<T>(List<T> current, IReadOnlyDictionary<int, decimal> shares) where T : Share, new()
    {
        // con borrado restringido no basta con sacarlas de la lista
        _context.RemoveRange(current.Where(x => !shares.ContainsKey(x.UserID)).ToList());

        foreach (var (userID, amount) in shares)
        {
            if (current.Find(x => x.UserID == userID) is { } share)
                share.Amount = amount;
            else
                current.Add(new T { UserID = userID, Amount = amount });
        }
    }
    #endregion
}
