using System.ComponentModel.DataAnnotations;

using Cuentia.Shared.DTOs.Common;

namespace Cuentia.Shared.DTOs.Expense;

public class ExpenseCreateDto : MovementCreateDto
{
    /// <summary>
    /// Lo que le toca pagar a la otra persona del grupo. Si no se envía, la mitad. Sin grupo no se tiene en cuenta.
    /// </summary>
    [Range(typeof(decimal), "0", "9999999999999999")]
    public decimal? PartnerShare { get; set; }
}
