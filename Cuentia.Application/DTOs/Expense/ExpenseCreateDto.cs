using System.ComponentModel.DataAnnotations;

namespace Cuentia.Application.DTOs.Expense;

public class ExpenseCreateDto
{
    [Range(typeof(decimal), "0", "9999999999999999")]
    public decimal Amount { get; set; }

    [Required]
    [StringLength(2000)]
    public string Description { get; set; } = null!;


    public int CurrencyID { get; set; }

    public int CategoryID { get; set; }

    public int PaymentMethodID { get; set; }

    public int AccountID { get; set; }

    public int? ExpensesGroupID { get; set; }

    public DateTime MovementDate { get; set; }
}
