using Cuentia.Shared.DTOs.Common;
using Cuentia.Shared.Enums;

namespace Cuentia.Shared.DTOs.PlannedExpense;

/// <summary>
/// En un previsto, MovementDate es la próxima fecha de pago.
/// </summary>
public class PlannedExpenseReadDto : SharedExpenseReadDto
{
    public ExpenseFrequency Frequency { get; set; }

    public int DayOfMonth { get; set; }
}
