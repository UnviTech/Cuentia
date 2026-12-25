using Cuentia.Application.DTOs.Common;

namespace Cuentia.Application.DTOs.Language;

public class LanguageReadDto : ReadDtoBase
{
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
}
