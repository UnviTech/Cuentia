using Cuentia.Shared.DTOs.ExpensesGroup;

namespace Cuentia.Web.Services;

/// <summary>
/// Lo que ha gastado cada persona de un grupo en una moneda. Las transferencias no cuentan.
/// </summary>
public record GroupBalance(int CurrencyID, decimal Mine, decimal Theirs)
{
    public decimal Difference => Mine - Theirs;

    /// <summary>
    /// Un saldo por moneda, primero la que más se usa.
    /// </summary>
    public static List<GroupBalance> Of(ExpensesGroupReadWithRelationsDto group, int me)
        => group.Expenses.GroupBy(x => x.CurrencyID)
            .OrderByDescending(x => x.Count())
            .Select(x => new GroupBalance(x.Key, x.Where(e => e.UserID == me).Sum(e => e.Amount), x.Where(e => e.UserID != me).Sum(e => e.Amount)))
            .ToList();

    public static string PartnerOf(ExpensesGroupReadWithRelationsDto group, int me)
        => (group.OwnerID == me ? group.Guest : group.Owner)!.UserName;

    public string Describe(Store store, string partner) => Difference switch
    {
        0 => $"{partner} y tú habéis pagado lo mismo",
        > 0 => $"Has pagado {store.Money(Difference, CurrencyID)} más que {partner}",
        _ => $"{partner} ha pagado {store.Money(-Difference, CurrencyID)} más que tú"
    };
}
