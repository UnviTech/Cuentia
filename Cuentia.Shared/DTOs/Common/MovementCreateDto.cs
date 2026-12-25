using System.ComponentModel.DataAnnotations;

namespace Cuentia.Shared.DTOs.Common;

/// <summary>
/// Campos comunes de gastos y transferencias.
/// </summary>
public abstract class MovementCreateDto
{
    [Range(typeof(decimal), "0", "9999999999999999")]
    public decimal Amount { get; set; }

    [Required]
    [StringLength(2000)]
    public string Description { get; set; } = null!;

    public DateTime MovementDate { get; set; }

    public int CurrencyID { get; set; }

    public int CategoryID { get; set; }

    public int PaymentMethodID { get; set; }

    public int AccountID { get; set; }

    /// <summary>
    /// Grupo con el que se comparte. Sin grupo, el movimiento es personal.
    /// </summary>
    public int? ExpensesGroupID { get; set; }
}
