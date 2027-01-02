namespace Cuentia.Shared.DTOs.Common;

/// <summary>
/// Campos comunes de los gastos y los gastos previstos, que se reparten en un grupo.
/// </summary>
public abstract class SharedExpenseUpdateDto : MovementUpdateDto
{
    /// <summary>
    /// Lo que le toca a cada miembro del grupo, incluido quien paga. Suma el importe. Si no se envía, se mantiene la proporción.
    /// </summary>
    public List<ShareDto>? Shares { get; set; }
}
