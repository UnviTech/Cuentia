using System;
using System.Collections.Generic;
using Cuentia.Shared.DTOs.Common;
using Cuentia.Shared.DTOs.User;
using Cuentia.Shared.DTOs.Category;
using Cuentia.Shared.DTOs.Expense;
using Cuentia.Shared.DTOs.Settlement;
using Cuentia.Shared.DTOs.Transfer;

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
