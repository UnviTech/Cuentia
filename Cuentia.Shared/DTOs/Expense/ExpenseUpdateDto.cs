using Cuentia.Shared.DTOs.Common;

namespace Cuentia.Shared.DTOs.Expense;

public class ExpenseUpdateDto : MovementUpdateDto
{
    /// <summary>
    /// Lo que le toca a cada miembro del grupo, incluido quien paga. Suma el importe. Si no se envía, se mantiene la proporción.
    /// </summary>
    public List<ShareDto>? Shares { get; set; }
}
