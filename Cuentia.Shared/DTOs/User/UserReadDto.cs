using Cuentia.Shared.DTOs.Common;

namespace Cuentia.Shared.DTOs.User;

public class UserReadDto : ReadDtoBase
{
    public string UserName { get; set; } = null!;

    public string Email { get; set; } = null!;
}
