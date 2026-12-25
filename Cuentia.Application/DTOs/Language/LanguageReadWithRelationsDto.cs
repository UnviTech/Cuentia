using Cuentia.Application.DTOs.Common;
using Cuentia.Application.DTOs.User;

namespace Cuentia.Application.DTOs.Language;

public class LanguageReadWithRelationsDto : LanguageReadDto
{
    public List<UserReadDto> Users { get; set; } = new List<UserReadDto>();
}
