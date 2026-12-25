using Cuentia.Application.DTOs.Common;
using Cuentia.Application.DTOs.Language;

namespace Cuentia.Application.DTOs.LanguageResource;

public class LanguageResourceReadWithRelationsDto : LanguageResourceReadDto 
{
    public LanguageReadDto? Language { get; set; }
}
