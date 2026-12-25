using Cuentia.Shared.DTOs.Common;
using Cuentia.Shared.DTOs.Language;

namespace Cuentia.Shared.DTOs.LanguageResource;

public class LanguageResourceReadWithRelationsDto : LanguageResourceReadDto 
{
    public LanguageReadDto? Language { get; set; }
}
