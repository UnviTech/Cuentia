using System;
using Cuentia.Shared.DTOs.Common;

namespace Cuentia.Shared.DTOs.Expense;

public class ExpenseReadDto : ReadDtoBase
{
    public decimal Amount { get; set; }

    public string Description { get; set; } = null!;

    public DateTime MovementDate { get; set; }

    public int UserID { get; set; }

    public int CurrencyID { get; set; }

    public int CategoryID { get; set; }

    public int PaymentMethodID { get; set; }

    public int AccountID { get; set; }

    public int? ExpensesGroupID { get; set; }
}
