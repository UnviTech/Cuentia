using System;
using System.Collections.Generic;
using Cuentia.Shared.DTOs.Expense;

namespace Cuentia.Shared.DTOs.PaymentMethod;

public class PaymentMethodReadWithRelationsDto : PaymentMethodReadDto
{
    public List<ExpenseReadDto> Expenses { get; set; } = new List<ExpenseReadDto>();
}
