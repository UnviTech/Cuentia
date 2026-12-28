namespace Cuentia.Shared;

/// <summary>
/// Reparto de un gasto entre los dos miembros de un grupo. La web y la API calculan lo mismo.
/// </summary>
public static class ExpenseSplit
{
    /// <summary>
    /// Lo que le toca a la otra persona a medias. Si sobra un céntimo, lo asume quien paga.
    /// </summary>
    public static decimal Half(decimal amount) => decimal.Round(amount / 2, 2, MidpointRounding.ToZero);
}
