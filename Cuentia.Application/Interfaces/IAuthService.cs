using Cuentia.Application.DTOs.Auth;
using Cuentia.Application.DTOs.User;
using Cuentia.Application.Responses;

namespace Cuentia.Application.Interfaces;

public interface IAuthService
{
    Task<UserReadDto> Register(UserCreateDto dto);
    Task<JWTBearerResponse> Login(LoginUserDto dto);
}
