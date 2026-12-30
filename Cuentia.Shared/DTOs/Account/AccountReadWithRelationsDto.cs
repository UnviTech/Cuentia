using Cuentia.Shared.DTOs.Currency;
using Cuentia.Shared.DTOs.Expense;
using Cuentia.Shared.DTOs.User;

namespace Cuentia.Shared.DTOs.Account;

public class AccountReadWithRelationsDto : AccountReadDto
{
    public UserReadDto? User { get; set; }

    public CurrencyReadDto? Currency { get; set; }

    public List<ExpenseReadDto> Expenses { get; set; } = new List<ExpenseReadDto>();
}
