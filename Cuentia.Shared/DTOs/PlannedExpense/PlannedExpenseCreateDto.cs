using System.ComponentModel.DataAnnotations;

using Cuentia.Shared.DTOs.Common;
using Cuentia.Shared.Enums;

namespace Cuentia.Shared.DTOs.PlannedExpense;

public class PlannedExpenseCreateDto : MovementCreateDto
{
    /// <summary>
    /// 1 una vez, 2 cada semana, 3 cada mes, 4 cada año.
    /// </summary>
    [Required]
    [EnumDataType(typeof(ExpenseFrequency))]
    public ExpenseFrequency? Frequency { get; set; }

    /// <summary>
    /// Lo que le toca a cada miembro del grupo, incluido quien paga. Suma el importe. Si no se envía, a partes iguales entre todos. Sin grupo no se tiene en cuenta.
    /// </summary>
    public List<ShareDto>? Shares { get; set; }
}
