using Cuentia.Shared.DTOs.Account;
using Cuentia.Shared.DTOs.Expense;

namespace Cuentia.Shared.DTOs.User;

public class UserReadWithRelationsDto : UserReadDto
{
    public List<AccountReadDto> Accounts { get; set; } = new List<AccountReadDto>();

    public List<ExpenseReadDto> Expenses { get; set; } = new List<ExpenseReadDto>();
}
