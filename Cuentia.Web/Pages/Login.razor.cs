using Cuentia.Shared.DTOs.Auth;
using Cuentia.Web.Services;

using Microsoft.AspNetCore.Components;

namespace Cuentia.Web.Pages;

public partial class Login
{
    [Inject] private ApiClient Api { get; set; } = null!;
    [Inject] private Session Session { get; set; } = null!;
    [Inject] private NavigationManager Nav { get; set; } = null!;

    private readonly LoginUserDto dto = new() { Email = "", Password = "" };
    private bool busy;
    private string? error;

    protected override void OnInitialized()
    {
        if (Session.IsActive)
            Nav.NavigateTo("");
    }

    private async Task Submit()
    {
        busy = true;
        error = null;
        try
        {
            await Api.Login(dto);
            Nav.NavigateTo("");
        }
        catch (ApiException ex)
        {
            error = ex.Message;
        }
        busy = false;
    }
}
