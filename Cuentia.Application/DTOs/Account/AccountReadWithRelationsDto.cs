using System;
using System.Collections.Generic;
using Cuentia.Application.DTOs.User;
using Cuentia.Application.DTOs.Currency;
using Cuentia.Application.DTOs.Expense;

namespace Cuentia.Application.DTOs.Account;

public class AccountReadWithRelationsDto : AccountReadDto
{
    public UserReadDto? User { get; set; }

    public CurrencyReadDto? Currency { get; set; }

    public List<ExpenseReadDto> Expenses { get; set; } = new List<ExpenseReadDto>();
}
