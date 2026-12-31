using Cuentia.Shared;
using Cuentia.Shared.DTOs.ExpensesGroup;
using Cuentia.Shared.DTOs.Settlement;
using Cuentia.Shared.Enums;
using Cuentia.Shared.Resources;

namespace Cuentia.Web.Services;

/// <summary>
/// Cómo está un grupo en una moneda.
/// </summary>
/// <param name="Mine">Lo que has pagado.</param>
/// <param name="Theirs">Lo que ha pagado el resto.</param>
/// <param name="Net">Saldo de cada persona. Positivo si le deben.</param>
/// <param name="Payments">Pagos que dejan a todos en paz.</param>
public record GroupBalance(int CurrencyID, decimal Mine, decimal Theirs, Dictionary<int, decimal> Net, List<SuggestedPayment> Payments)
{
    /// <summary>
    /// Uno por moneda, primero la que más se usa.
    /// </summary>
    public static List<GroupBalance> Of(ExpensesGroupReadWithRelationsDto group, int me)
        // también las monedas que solo tienen pagos: si se eliminan sus gastos, lo saldado pasa a deberse
        => group.Expenses.Select(x => x.CurrencyID).Concat(group.Settlements.Select(x => x.CurrencyID))
            .GroupBy(x => x)
            .OrderByDescending(x => x.Count())
            .Select(x =>
            {
                var expenses = group.Expenses.FindAll(e => e.CurrencyID == x.Key);
                var mine = expenses.Where(e => e.UserID == me).Sum(e => e.Amount);
                var net = NetBalance.Of(expenses, group.Settlements.FindAll(s => s.CurrencyID == x.Key));
                // quien aún no tiene gastos también sale, a cero
                foreach (var member in group.Members.Where(m => m.Status == GroupMemberStatus.Active))
                    net.TryAdd(member.UserID, 0);
                return new GroupBalance(x.Key, mine, expenses.Sum(e => e.Amount) - mine, net, NetBalance.Suggest(net));
            })
            .ToList();

    /// <summary>
    /// Quien participa ahora, sin contarte a ti.
    /// </summary>
    public static List<GroupMemberReadDto> OthersOf(ExpensesGroupReadDto group, int me)
        => group.Members.FindAll(x => x.UserID != me && x.Status == GroupMemberStatus.Active);

    public static string NameOf(ExpensesGroupReadDto group, int userID) => group.Members.Find(x => x.UserID == userID)?.UserName ?? "";

    /// <summary>
    /// Pagos tuyos que apuntó la otra persona y en los que falta tu cuenta.
    /// </summary>
    public static List<SettlementReadDto> PendingOf(ExpensesGroupReadWithRelationsDto group, int me)
        => group.Settlements.FindAll(x => (x.PayerID == me && !x.PayerConfirmed) || (x.PayeeID == me && !x.PayeeConfirmed));

    /// <summary>
    /// Tu saldo en una frase. Dice con quién si solo hay una persona.
    /// </summary>
    public string Describe(Store store, ExpensesGroupReadDto group, int me)
    {
        var owed = Net.GetValueOrDefault(me);
        var money = store.Money(Math.Abs(owed), CurrencyID);
        var with = Payments.FindAll(x => x.PayerID == me || x.PayeeID == me);
        return owed switch
        {
            0 => Payments.Count == 0 ? Texts.Even : Texts.YouAreEven,
            > 0 => with.Count == 1 ? string.Format(Texts.PartnerOwesYou, NameOf(group, with[0].PayerID), money) : string.Format(Texts.YouAreOwed, money),
            _ => with.Count == 1 ? string.Format(Texts.YouOwePartner, money, NameOf(group, with[0].PayeeID)) : string.Format(Texts.YouOwe, money)
        };
    }
}
