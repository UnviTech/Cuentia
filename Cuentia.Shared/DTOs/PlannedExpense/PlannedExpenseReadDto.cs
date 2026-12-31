using Cuentia.Shared.DTOs.Common;
using Cuentia.Shared.Enums;

namespace Cuentia.Shared.DTOs.PlannedExpense;

/// <summary>
/// En un previsto, MovementDate es la próxima fecha de pago.
/// </summary>
public class PlannedExpenseReadDto : MovementReadDto
{
    public ExpenseFrequency Frequency { get; set; }

    public int DayOfMonth { get; set; }

    /// <summary>
    /// Lo que le toca a cada miembro del grupo, incluido el autor. Vacío en un gasto personal.
    /// </summary>
    public List<ShareDto> Shares { get; set; } = new List<ShareDto>();
}
