using Cuentia.Shared.DTOs.Auth;
using Cuentia.Shared.DTOs.User;
using Cuentia.Web.Services;

using Microsoft.AspNetCore.Components;

namespace Cuentia.Web.Pages;

public partial class Register
{
    [Inject] private ApiClient Api { get; set; } = null!;
    [Inject] private NavigationManager Nav { get; set; } = null!;

    private readonly UserCreateDto dto = new() { UserName = "", Email = "", Password = "" };
    private bool busy;
    private string? error;

    private async Task Submit()
    {
        busy = true;
        error = null;
        try
        {
            await Api.Post<UserReadDto>("auth/register", dto);
            await Api.Login(new LoginUserDto { Email = dto.Email, Password = dto.Password });
            Nav.NavigateTo("");
        }
        catch (ApiException ex)
        {
            error = ex.Message;
        }
        busy = false;
    }
}
