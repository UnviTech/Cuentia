using System;
using System.Collections.Generic;
using System.Text;

using Cuentia.Domain.Models.Common;

namespace Cuentia.Domain.Models;

public class Account : BaseModel
{
    #region Properties
    public string AccountName { get; set; } = null!;
    public string IBAN { get; set; } = null!;
    public decimal Amount { get; set; }
    public string Provider { get; set; } = null!;
    #endregion

    #region Related Properties
    public User? User { get; set; } = null!;
    public int UserID { get; set; }

    /// <summary>
    /// Moneda del saldo. Todos los movimientos de la cuenta deben estar en ella.
    /// </summary>
    public Currency? Currency { get; set; }
    public int CurrencyID { get; set; }

    public List<Expense> Expenses { get; set; } = new List<Expense>();
    public List<Transfer> Transfers { get; set; } = new List<Transfer>();
    #endregion
}
