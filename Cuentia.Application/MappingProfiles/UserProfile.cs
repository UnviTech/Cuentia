using Cuentia.Application.DTOs.User;
using Cuentia.Domain.Models;

using AutoMapper;

namespace Cuentia.Application.MappingProfiles;

public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<User, UserReadDto>().ReverseMap();
        CreateMap<User, UserReadWithRelationsDto>().ReverseMap();
        CreateMap<UserCreateDto, User>().ReverseMap();
    }
}
