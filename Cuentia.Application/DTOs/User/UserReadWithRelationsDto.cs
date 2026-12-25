using Cuentia.Application.DTOs.Account;
using Cuentia.Application.DTOs.Expense;
using Cuentia.Application.DTOs.Language;

namespace Cuentia.Application.DTOs.User;

public class UserReadWithRelationsDto : UserReadDto
{
    public LanguageReadDto? Language { get; set; }
    public List<AccountReadDto> Accounts { get; set; } = new List<AccountReadDto>();

    public List<ExpenseReadDto> Expenses { get; set; } = new List<ExpenseReadDto>();
}
