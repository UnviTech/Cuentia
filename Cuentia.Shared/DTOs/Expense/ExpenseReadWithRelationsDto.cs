using Cuentia.Shared.DTOs.User;
using Cuentia.Shared.DTOs.Currency;
using Cuentia.Shared.DTOs.Category;
using Cuentia.Shared.DTOs.PaymentMethod;
using Cuentia.Shared.DTOs.Account;
using Cuentia.Shared.DTOs.ExpensesGroup;

namespace Cuentia.Shared.DTOs.Expense;

public class ExpenseReadWithRelationsDto : ExpenseReadDto
{
    public UserReadDto? User { get; set; }

    public CurrencyReadDto? Currency { get; set; }

    public CategoryReadDto? Category { get; set; }

    public PaymentMethodReadDto? PaymentMethod { get; set; }

    public AccountReadDto? Account { get; set; }

    public ExpensesGroupReadDto? ExpensesGroup { get; set; }
}
