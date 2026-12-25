namespace Cuentia.Domain.Models.Common;

public abstract class Movement : BaseModel
{
    #region Properties
    public decimal Amount { get; set; }
    public string Description { get; set; } = null!;
    public DateTime MovementDate { get; set; }

    /// <summary>
    /// Cuánto cambia el saldo de la cuenta por este movimiento: positivo si suma, negativo si resta.
    /// Se calcula, no se guarda en la base de datos.
    /// </summary>
    public abstract decimal BalanceEffect { get; }
    #endregion

    #region Related Properties
    public int UserID { get; set; }
    public User? User { get; set; }

    public int CurrencyID { get; set; }
    public Currency? Currency { get; set; }

    public int CategoryID { get; set; }
    public Category? Category { get; set; }

    public int PaymentMethodID { get; set; }
    public PaymentMethod? PaymentMethod { get; set; }

    public int AccountID { get; set; }
    public Account? Account { get; set; }
    #endregion
}
