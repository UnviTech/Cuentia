using Cuentia.Shared.DTOs.Common;
using Cuentia.Shared.DTOs.User;

namespace Cuentia.Shared.DTOs.Language;

public class LanguageReadWithRelationsDto : LanguageReadDto
{
    public List<UserReadDto> Users { get; set; } = new List<UserReadDto>();
}
