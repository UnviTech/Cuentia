using Cuentia.Shared.DTOs.Auth;
using Cuentia.Shared.DTOs.User;
using Cuentia.Shared.Responses;

namespace Cuentia.Application.Interfaces;

public interface IAuthService
{
    Task<UserReadDto> Register(UserCreateDto dto);
    Task<JWTBearerResponse> Login(LoginUserDto dto);
}
