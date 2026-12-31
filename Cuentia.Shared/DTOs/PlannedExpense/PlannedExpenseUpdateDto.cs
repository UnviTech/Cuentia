using System.ComponentModel.DataAnnotations;

using Cuentia.Shared.DTOs.Common;
using Cuentia.Shared.Enums;

namespace Cuentia.Shared.DTOs.PlannedExpense;

public class PlannedExpenseUpdateDto : MovementUpdateDto
{
    /// <summary>
    /// 1 una vez, 2 cada semana, 3 cada mes, 4 cada año.
    /// </summary>
    [EnumDataType(typeof(ExpenseFrequency))]
    public ExpenseFrequency? Frequency { get; set; }

    /// <summary>
    /// Lo que le toca a cada miembro del grupo, incluido quien paga. Suma el importe. Si no se envía, se mantiene la proporción.
    /// </summary>
    public List<ShareDto>? Shares { get; set; }
}
