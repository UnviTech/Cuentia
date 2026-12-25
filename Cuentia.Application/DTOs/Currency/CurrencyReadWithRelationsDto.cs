using System;
using System.Collections.Generic;
using Cuentia.Application.DTOs.Expense;

namespace Cuentia.Application.DTOs.Currency;

public class CurrencyReadWithRelationsDto : CurrencyReadDto
{
    public List<ExpenseReadDto> Expenses { get; set; } = new List<ExpenseReadDto>();
}
