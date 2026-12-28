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
    /// Lo que le toca pagar a la otra persona del grupo. Si no se envía, no cambia, aunque cambie el importe.
    /// </summary>
    [Range(typeof(decimal), "0", "9999999999999999")]
    public decimal? PartnerShare { get; set; }
}
