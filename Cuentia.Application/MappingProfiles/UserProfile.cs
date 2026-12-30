using AutoMapper;

using Cuentia.Domain.Models;
using Cuentia.Shared.DTOs.User;

namespace Cuentia.Application.MappingProfiles;

public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<User, UserReadDto>().ReverseMap();
        CreateMap<User, UserWithRoleReadDto>().ReverseMap();
        CreateMap<User, UserReadWithRelationsDto>().ReverseMap();
        CreateMap<UserCreateDto, User>().ReverseMap();
    }
}
