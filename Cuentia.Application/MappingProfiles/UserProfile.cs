using Cuentia.Domain.Models;
using Cuentia.Shared.DTOs.User;

namespace Cuentia.Application.MappingProfiles;

public class UserProfile : CuentiaProfile<User, UserReadDto, UserReadWithRelationsDto, UserCreateDto>
{
    public UserProfile()
    {
        CreateMap<User, UserWithRoleReadDto>().ReverseMap();
    }
}
