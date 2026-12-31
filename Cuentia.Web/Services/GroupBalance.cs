using Cuentia.Shared.DTOs.Expense;
using Cuentia.Shared.DTOs.ExpensesGroup;
using Cuentia.Shared.DTOs.Settlement;
using Cuentia.Shared.Resources;

namespace Cuentia.Web.Services;

/// <summary>
/// Lo que ha pagado cada persona de un grupo en una moneda y lo que se deben. De la deuda se descuenta lo ya saldado.
/// </summary>
/// <param name="Owed">Lo que te debe la otra persona. Negativo si debes tú.</param>
public record GroupBalance(int CurrencyID, decimal Mine, decimal Theirs, decimal Owed)
{
    /// <summary>
    /// Un saldo por moneda, primero la que más se usa.
    /// </summary>
    public static List<GroupBalance> Of(ExpensesGroupReadWithRelationsDto group, int me)
        // también las monedas que solo tienen pagos: si se eliminan sus gastos, lo saldado pasa a deberse
        => group.Expenses.Select(x => x.CurrencyID).Concat(group.Settlements.Select(x => x.CurrencyID))
            .GroupBy(x => x)
            .OrderByDescending(x => x.Count())
            .Select(x =>
            {
                var mine = group.Expenses.FindAll(e => e.CurrencyID == x.Key && e.UserID == me);
                var theirs = group.Expenses.FindAll(e => e.CurrencyID == x.Key && e.UserID != me);
                var settled = group.Settlements.FindAll(s => s.CurrencyID == x.Key).Sum(s => s.PayerID == me ? s.Amount : -s.Amount);
                return new GroupBalance(x.Key, mine.Sum(e => e.Amount), theirs.Sum(e => e.Amount), Share(mine) - Share(theirs) + settled);
            })
            .ToList();

    public static string PartnerOf(ExpensesGroupReadWithRelationsDto group, int me)
        => (group.OwnerID == me ? group.Guest : group.Owner)!.UserName;

    /// <summary>
    /// Pagos que apuntó la otra persona y en los que falta tu cuenta.
    /// </summary>
    public static List<SettlementReadDto> PendingOf(ExpensesGroupReadWithRelationsDto group, int me)
        => group.Settlements.FindAll(x => !(x.PayerID == me ? x.PayerConfirmed : x.PayeeConfirmed));

    public string Describe(Store store, string partner) => Owed switch
    {
        0 => Texts.Even,
        > 0 => string.Format(Texts.PartnerOwesYou, partner, store.Money(Owed, CurrencyID)),
        _ => string.Format(Texts.YouOwePartner, store.Money(-Owed, CurrencyID), partner)
    };

    private static decimal Share(List<ExpenseReadDto> expenses) => expenses.Sum(x => x.Shares.Where(s => s.UserID != x.UserID).Sum(s => s.Amount));
}
