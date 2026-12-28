using Cuentia.Shared.DTOs.Expense;
using Cuentia.Shared.DTOs.ExpensesGroup;

namespace Cuentia.Web.Services;

/// <summary>
/// Lo que ha pagado cada persona de un grupo en una moneda y lo que se deben. Las transferencias no cuentan.
/// </summary>
/// <param name="Owed">Lo que te debe la otra persona. Negativo si debes tú.</param>
public record GroupBalance(int CurrencyID, decimal Mine, decimal Theirs, decimal Owed)
{
    /// <summary>
    /// Un saldo por moneda, primero la que más se usa.
    /// </summary>
    public static List<GroupBalance> Of(ExpensesGroupReadWithRelationsDto group, int me)
        => group.Expenses.GroupBy(x => x.CurrencyID)
            .OrderByDescending(x => x.Count())
            .Select(x =>
            {
                var mine = x.Where(e => e.UserID == me).ToList();
                var theirs = x.Where(e => e.UserID != me).ToList();
                return new GroupBalance(x.Key, mine.Sum(e => e.Amount), theirs.Sum(e => e.Amount), Share(mine) - Share(theirs));
            })
            .ToList();

    public static string PartnerOf(ExpensesGroupReadWithRelationsDto group, int me)
        => (group.OwnerID == me ? group.Guest : group.Owner)!.UserName;

    public string Describe(Store store, string partner) => Owed switch
    {
        0 => "Estáis en paz",
        > 0 => $"{partner} te debe {store.Money(Owed, CurrencyID)}",
        _ => $"Le debes {store.Money(-Owed, CurrencyID)} a {partner}"
    };

    private static decimal Share(List<ExpenseReadDto> expenses) => expenses.Sum(x => x.PartnerShare ?? 0);
}
