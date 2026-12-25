using System;
using System.ComponentModel.DataAnnotations;

namespace Cuentia.Application.DTOs.Category;

public class CategoryUpdateDto
{
    [StringLength(55)]
    public string? Name { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
