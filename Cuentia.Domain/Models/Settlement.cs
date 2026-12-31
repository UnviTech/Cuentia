using Cuentia.Domain.Models.Common;

namespace Cuentia.Domain.Models;

/// <summary>
/// Pago con el que un miembro de un grupo salda lo que debe al otro.
/// La deuda baja al registrarlo; cada saldo cambia con la transferencia de su dueño.
/// </summary>
public class Settlement : BaseModel
{
    #region Properties
    public decimal Amount { get; set; }
    public DateTime MovementDate { get; set; }

    /// <summary>
    /// Falso si se pagó a distancia, que exige comprobante. Null en los pagos anteriores a que se preguntara.
    /// </summary>
    public bool? InPerson { get; set; }

    /// <summary>
    /// Tipo de la imagen del comprobante. Null si no lo hay.
    /// </summary>
    public string? ReceiptContentType { get; set; }
    #endregion

    #region Related Properties
    public int ExpensesGroupID { get; set; }
    public ExpensesGroup? ExpensesGroup { get; set; }

    public int CurrencyID { get; set; }
    public Currency? Currency { get; set; }

    /// <summary>
    /// Quien debía el dinero.
    /// </summary>
    public int PayerID { get; set; }
    public User? Payer { get; set; }

    public int PayeeID { get; set; }
    public User? Payee { get; set; }

    /// <summary>
    /// Una por persona. Falta la de quien todavía no ha dicho qué cuenta usa.
    /// </summary>
    public List<Transfer> Transfers { get; set; } = new List<Transfer>();

    public SettlementReceipt? Receipt { get; set; }
    #endregion
}
