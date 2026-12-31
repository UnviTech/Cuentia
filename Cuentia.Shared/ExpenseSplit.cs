namespace Cuentia.Shared;

/// <summary>
/// Reparto de un gasto entre los miembros de un grupo: lo que le toca a cada uno, incluido quien paga. La web y la API calculan lo mismo.
/// </summary>
public static class ExpenseSplit
{
    /// <summary>
    /// A partes iguales. Los céntimos que sobran los asume quien paga.
    /// </summary>
    public static Dictionary<int, decimal> Equal(decimal amount, IEnumerable<int> userIDs, int payerID)
        => Proportional(amount, userIDs.ToDictionary(x => x, _ => 1m), payerID);

    /// <summary>
    /// En proporción a unos pesos, sean porcentajes o importes. Quien tiene un cero no participa.
    /// </summary>
    public static Dictionary<int, decimal> Proportional(decimal amount, IReadOnlyDictionary<int, decimal> weights, int payerID)
    {
        var total = weights.Values.Sum();
        var shares = weights.Where(x => x.Value > 0).OrderBy(x => x.Key)
            .ToDictionary(x => x.Key, x => decimal.Round(amount * x.Value / total, 2, MidpointRounding.ToZero));

        var remainder = amount - shares.Values.Sum();
        if (shares.ContainsKey(payerID))
        {
            shares[payerID] += remainder;
            return shares;
        }

        // quien paga no participa: un céntimo a cada uno hasta que no sobre ninguno
        foreach (var userID in shares.Keys.ToList())
        {
            if (remainder <= 0)
                break;
            shares[userID] += 0.01m;
            remainder -= 0.01m;
        }
        return shares;
    }

    /// <summary>
    /// El mismo reparto para otro importe o para otra persona que paga. A partes iguales sigue siéndolo; si no, se mantiene la proporción.
    /// </summary>
    public static Dictionary<int, decimal> Rescale(IReadOnlyDictionary<int, decimal> shares, int previousPayerID, decimal amount, int payerID)
        => IsEqual(shares, previousPayerID) ? Equal(amount, shares.Keys, payerID) : Proportional(amount, shares, payerID);

    public static bool IsEqual(IReadOnlyDictionary<int, decimal> shares, int payerID)
        => AreSame(shares, Equal(shares.Values.Sum(), shares.Keys, payerID));

    public static bool AreSame(IReadOnlyDictionary<int, decimal> one, IReadOnlyDictionary<int, decimal> other)
        => one.Count == other.Count && one.All(x => other.TryGetValue(x.Key, out var amount) && amount == x.Value);
}
