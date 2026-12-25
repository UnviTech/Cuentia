using System;
using System.ComponentModel.DataAnnotations;

namespace Cuentia.Application.DTOs.ExpensesGroup;

public class ExpensesGroupUpdateDto
{
    [StringLength(55, MinimumLength = 1)]
    public string? Name { get; set; }

    [StringLength(2000, MinimumLength = 1)]
    public string? Description { get; set; }

    public int? CategoryID { get; set; }
}
