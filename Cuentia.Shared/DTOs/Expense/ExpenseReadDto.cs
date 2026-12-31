using Cuentia.Shared.DTOs.Common;

namespace Cuentia.Shared.DTOs.Expense;

public class ExpenseReadDto : MovementReadDto
{
    /// <summary>
    /// Lo que le toca a cada miembro del grupo, incluido el autor. Vacío en un gasto personal.
    /// </summary>
    public List<ShareDto> Shares { get; set; } = new List<ShareDto>();
}
