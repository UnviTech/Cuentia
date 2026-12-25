using System;
using System.Collections.Generic;
using Cuentia.Application.DTOs.Expense;

namespace Cuentia.Application.DTOs.Category;

public class CategoryReadWithRelationsDto : CategoryReadDto
{
    public List<ExpenseReadDto> Expenses { get; set; } = new List<ExpenseReadDto>();
}
