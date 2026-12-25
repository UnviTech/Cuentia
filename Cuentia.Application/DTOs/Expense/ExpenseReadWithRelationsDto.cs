using Cuentia.Application.DTOs.User;
using Cuentia.Application.DTOs.Currency;
using Cuentia.Application.DTOs.Category;
using Cuentia.Application.DTOs.PaymentMethod;
using Cuentia.Application.DTOs.Account;
using Cuentia.Application.DTOs.ExpensesGroup;

namespace Cuentia.Application.DTOs.Expense;

public class ExpenseReadWithRelationsDto : ExpenseReadDto
{
    public UserReadDto? User { get; set; }

    public CurrencyReadDto? Currency { get; set; }

    public CategoryReadDto? Category { get; set; }

    public PaymentMethodReadDto? PaymentMethod { get; set; }

    public AccountReadDto? Account { get; set; }

    public ExpensesGroupReadDto? ExpensesGroup { get; set; }
}
