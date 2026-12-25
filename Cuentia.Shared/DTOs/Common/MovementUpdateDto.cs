using System.ComponentModel.DataAnnotations;

namespace Cuentia.Shared.DTOs.Common;

/// <summary>
/// Campos comunes de gastos y transferencias.
/// </summary>
public abstract class MovementUpdateDto
{
    [Range(typeof(decimal), "0", "9999999999999999")]
    public decimal? Amount { get; set; }

    [StringLength(2000, MinimumLength = 1)]
    public string? Description { get; set; }

    public DateTime? MovementDate { get; set; }

    public int? CurrencyID { get; set; }

    public int? CategoryID { get; set; }

    public int? PaymentMethodID { get; set; }

    public int? AccountID { get; set; }

    public int? ExpensesGroupID { get; set; }
}
