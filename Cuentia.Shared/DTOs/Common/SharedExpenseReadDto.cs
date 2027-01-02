namespace Cuentia.Shared.DTOs.Common;

/// <summary>
/// Campos comunes de los gastos y los gastos previstos, que se reparten en un grupo.
/// </summary>
public abstract class SharedExpenseReadDto : MovementReadDto
{
    /// <summary>
    /// Lo que le toca a cada miembro del grupo, incluido el autor. Vacío en un gasto personal.
    /// </summary>
    public List<ShareDto> Shares { get; set; } = new List<ShareDto>();
}
