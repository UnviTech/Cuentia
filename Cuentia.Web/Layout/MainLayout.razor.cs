using Cuentia.Shared.DTOs.User;
using Cuentia.Web.Services;

using Microsoft.AspNetCore.Components;

namespace Cuentia.Web.Layout;

public partial class MainLayout : IDisposable
{
    [Inject] private Session Session { get; set; } = null!;
    [Inject] private Store Store { get; set; } = null!;
    [Inject] private Composer Composer { get; set; } = null!;
    [Inject] private NavigationManager Nav { get; set; } = null!;

    private bool loaded;
    private string? error;
    private UserReadDto? currentUser => Session.User;

    protected override async Task OnInitializedAsync()
    {
        Session.Ended += GoToLogin;

        if (Session.IsActive)
            await Load();
        else
            GoToLogin();
    }

    private async Task Load()
    {
        error = null;
        try
        {
            await Store.Load();
            loaded = true;
        }
        catch (ApiException ex)
        {
            error = ex.Message;
        }
    }

    private void GoToLogin() => Nav.NavigateTo("entrar");

    public void Dispose() => Session.Ended -= GoToLogin;
}
