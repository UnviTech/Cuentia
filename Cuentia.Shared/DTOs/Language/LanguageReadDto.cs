using Cuentia.Shared.DTOs.Common;

namespace Cuentia.Shared.DTOs.Language;

public class LanguageReadDto : ReadDtoBase
{
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
}
