using System.ComponentModel.DataAnnotations;

using Cuentia.Shared.DTOs.Common;

namespace Cuentia.Shared.DTOs.Expense;

public class ExpenseUpdateDto : MovementUpdateDto
{
    /// <summary>
    /// Lo que le toca pagar a la otra persona del grupo. Si no se envía, no cambia, aunque cambie el importe.
    /// </summary>
    [Range(typeof(decimal), "0", "9999999999999999")]
    public decimal? PartnerShare { get; set; }
}
