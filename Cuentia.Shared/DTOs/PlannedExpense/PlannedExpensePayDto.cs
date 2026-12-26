using System.ComponentModel.DataAnnotations;

namespace Cuentia.Shared.DTOs.PlannedExpense;

/// <summary>
/// Confirma el pago de un previsto. Lo que no se envía se toma del previsto.
/// </summary>
public class PlannedExpensePayDto
{
    /// <summary>
    /// Fecha prevista que se está pagando. Si ya no es la próxima, alguien la ha pagado antes.
    /// </summary>
    [Required]
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// Lo que se ha pagado de verdad.
    /// </summary>
    [Range(typeof(decimal), "0", "9999999999999999")]
    public decimal? Amount { get; set; }

    public DateTime? MovementDate { get; set; }

    public int? PaymentMethodID { get; set; }

    /// <summary>
    /// Cuenta de quien paga. Obligatoria si el previsto lo creó la otra persona del grupo.
    /// </summary>
    public int? AccountID { get; set; }
}
