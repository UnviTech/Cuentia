using System;
using System.ComponentModel.DataAnnotations;

namespace Cuentia.Shared.DTOs.Category;

public class CategoryUpdateDto
{
    [StringLength(55)]
    public string? Name { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
