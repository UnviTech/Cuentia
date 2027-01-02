using System.ComponentModel.DataAnnotations;

using Cuentia.Shared.DTOs.Common;
using Cuentia.Shared.Enums;

namespace Cuentia.Shared.DTOs.PlannedExpense;

public class PlannedExpenseCreateDto : SharedExpenseCreateDto
{
    /// <summary>
    /// 1 una vez, 2 cada semana, 3 cada mes, 4 cada año.
    /// </summary>
    [Required]
    [EnumDataType(typeof(ExpenseFrequency))]
    public ExpenseFrequency? Frequency { get; set; }
}
