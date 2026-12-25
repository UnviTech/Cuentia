using System;
using Cuentia.Application.DTOs.Common;

namespace Cuentia.Application.DTOs.Category;

public class CategoryReadDto : ReadDtoBase
{
    public string Name { get; set; } = null!;
}
