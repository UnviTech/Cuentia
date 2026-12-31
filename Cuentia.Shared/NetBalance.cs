using Cuentia.Shared.DTOs.Expense;
using Cuentia.Shared.DTOs.Settlement;

namespace Cuentia.Shared;

/// <summary>
/// Pago con el que una persona salda lo que debe a otra.
/// </summary>
public record SuggestedPayment(int PayerID, int PayeeID, decimal Amount);

/// <summary>
/// Saldo de cada persona de un grupo en una moneda. No importa quién debe a quién, solo cuánto pone o recibe cada una. La web y la API calculan lo mismo.
/// </summary>
public static class NetBalance
{
    /// <summary>
    /// Lo pagado menos lo que le toca, contando lo ya saldado. Positivo si le deben, negativo si debe. Entre todas suman cero.
    /// </summary>
    /// <param name="expenses">Los del grupo en una sola moneda.</param>
    /// <param name="settlements">Los del grupo en esa misma moneda. Cuentan aunque falte confirmarlos.</param>
    public static Dictionary<int, decimal> Of(IEnumerable<ExpenseReadDto> expenses, IEnumerable<SettlementReadDto> settlements)
    {
        var net = new Dictionary<int, decimal>();
        void Add(int userID, decimal amount) => net[userID] = net.GetValueOrDefault(userID) + amount;

        foreach (var x in expenses)
        {
            Add(x.UserID, x.Amount);
            foreach (var share in x.Shares)
                Add(share.UserID, -share.Amount);
        }
        foreach (var x in settlements)
        {
            Add(x.PayerID, x.Amount);
            Add(x.PayeeID, -x.Amount);
        }
        return net;
    }

    /// <summary>
    /// Pagos que dejan a todos en paz: quien más debe paga a quien más se le debe, y así hasta cero. Como mucho, uno menos que personas.
    /// </summary>
    public static List<SuggestedPayment> Suggest(IReadOnlyDictionary<int, decimal> net)
    {
        var pending = net.ToDictionary();
        var payments = new List<SuggestedPayment>();
        while (true)
        {
            // con el mismo importe decide el identificador: todos ven la misma propuesta
            var payer = pending.OrderBy(x => x.Value).ThenBy(x => x.Key).FirstOrDefault();
            var payee = pending.OrderByDescending(x => x.Value).ThenBy(x => x.Key).FirstOrDefault();
            var amount = Math.Min(-payer.Value, payee.Value);
            if (amount <= 0)
                return payments;

            payments.Add(new SuggestedPayment(payer.Key, payee.Key, amount));
            pending[payer.Key] += amount;
            pending[payee.Key] -= amount;
        }
    }
}
