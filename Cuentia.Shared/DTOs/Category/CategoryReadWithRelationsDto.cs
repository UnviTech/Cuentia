using System;
using System.Collections.Generic;
using Cuentia.Shared.DTOs.Expense;

namespace Cuentia.Shared.DTOs.Category;

public class CategoryReadWithRelationsDto : CategoryReadDto
{
    public List<ExpenseReadDto> Expenses { get; set; } = new List<ExpenseReadDto>();
}
