using System;
using System.Collections.Generic;
using Cuentia.Application.DTOs.Common;
using Cuentia.Application.DTOs.User;
using Cuentia.Application.DTOs.Category;
using Cuentia.Application.DTOs.Expense;

namespace Cuentia.Application.DTOs.ExpensesGroup;

public class ExpensesGroupReadWithRelationsDto : ExpensesGroupReadDto
{
    public UserReadDto? Owner { get; set; }

    public UserReadDto? Guest { get; set; }

    public CategoryReadDto? Category { get; set; }

    public List<ExpenseReadDto> Expenses { get; set; } = new List<ExpenseReadDto>();
}
