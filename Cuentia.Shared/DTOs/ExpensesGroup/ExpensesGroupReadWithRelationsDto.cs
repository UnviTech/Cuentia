using Cuentia.Shared.DTOs.Category;
using Cuentia.Shared.DTOs.Expense;
using Cuentia.Shared.DTOs.Settlement;
using Cuentia.Shared.DTOs.Transfer;
using Cuentia.Shared.DTOs.User;

namespace Cuentia.Shared.DTOs.ExpensesGroup;

public class ExpensesGroupReadWithRelationsDto : ExpensesGroupReadDto
{
    public UserReadDto? Owner { get; set; }

    public UserReadDto? Guest { get; set; }

    public CategoryReadDto? Category { get; set; }

    public List<ExpenseReadDto> Expenses { get; set; } = new List<ExpenseReadDto>();

    public List<TransferReadDto> Transfers { get; set; } = new List<TransferReadDto>();

    public List<SettlementReadDto> Settlements { get; set; } = new List<SettlementReadDto>();
}
