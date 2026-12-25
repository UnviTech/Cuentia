using System;
using System.Collections.Generic;
using Cuentia.Application.DTOs.Expense;

namespace Cuentia.Application.DTOs.PaymentMethod;

public class PaymentMethodReadWithRelationsDto : PaymentMethodReadDto
{
    public List<ExpenseReadDto> Expenses { get; set; } = new List<ExpenseReadDto>();
}
