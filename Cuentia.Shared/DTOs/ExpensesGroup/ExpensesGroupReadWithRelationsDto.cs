using Cuentia.Shared.DTOs.Category;
using Cuentia.Shared.DTOs.Expense;
using Cuentia.Shared.DTOs.Settlement;
using Cuentia.Shared.DTOs.Transfer;

namespace Cuentia.Shared.DTOs.ExpensesGroup;

public class ExpensesGroupReadWithRelationsDto : ExpensesGroupReadDto
{
    public CategoryReadDto? Category { get; set; }

    public List<ExpenseReadDto> Expenses { get; set; } = new List<ExpenseReadDto>();

    public List<TransferReadDto> Transfers { get; set; } = new List<TransferReadDto>();

    public List<SettlementReadDto> Settlements { get; set; } = new List<SettlementReadDto>();
}
