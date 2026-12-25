using System;
using Cuentia.Shared.DTOs.Common;

namespace Cuentia.Shared.DTOs.Category;

public class CategoryReadDto : ReadDtoBase
{
    public string Name { get; set; } = null!;
}
