using System;
using System.Collections.Generic;
using Cuentia.Shared.DTOs.Expense;

namespace Cuentia.Shared.DTOs.Currency;

public class CurrencyReadWithRelationsDto : CurrencyReadDto
{
    public List<ExpenseReadDto> Expenses { get; set; } = new List<ExpenseReadDto>();
}
