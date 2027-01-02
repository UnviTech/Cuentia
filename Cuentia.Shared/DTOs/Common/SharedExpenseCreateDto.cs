namespace Cuentia.Shared.DTOs.Common;

/// <summary>
/// Campos comunes de los gastos y los gastos previstos, que se reparten en un grupo.
/// </summary>
public abstract class SharedExpenseCreateDto : MovementCreateDto
{
    /// <summary>
    /// Lo que le toca a cada miembro del grupo, incluido quien paga. Suma el importe. Si no se envía, a partes iguales entre todos. Sin grupo no se tiene en cuenta.
    /// </summary>
    public List<ShareDto>? Shares { get; set; }
}
