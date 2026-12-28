using Cuentia.Shared.DTOs.User;
using Cuentia.Web.Services;

using Microsoft.AspNetCore.Components;

namespace Cuentia.Web.Pages;

public partial class Admin
{
    [Inject] private ApiClient Api { get; set; } = null!;
    [Inject] private Session Session { get; set; } = null!;

    private UserWithRoleReadDto[] users = [];
    private string search = "";
    private bool busy;
    private string? error, listError;

    protected override async Task OnInitializedAsync()
    {
        await Load();
    }

    private async Task Load()
    {
        listError = null;
        try
        {
            users = (await Api.Get<IEnumerable<UserWithRoleReadDto>>("users"))?.ToArray() ?? [];
        }
        catch (ApiException ex)
        {
            listError = ErrorText.Translate(ex.Message);
        }
    }

    private void Search() { }

    private async Task GrantAdmin(UserWithRoleReadDto user)
    {
        busy = true;
        error = null;
        try
        {
            await Api.Put<object>($"users/{user.ID}/admin", null);
            await Load();
        }
        catch (ApiException ex)
        {
            error = ErrorText.Translate(ex.Message);
        }
        busy = false;
    }

    private async Task RevokeAdmin(UserWithRoleReadDto user)
    {
        busy = true;
        error = null;
        try
        {
            await Api.Delete($"users/{user.ID}/admin");
            await Load();
        }
        catch (ApiException ex)
        {
            error = ErrorText.Translate(ex.Message);
        }
        busy = false;
    }

    private async Task DeleteUser(UserWithRoleReadDto user)
    {
        busy = true;
        error = null;
        try
        {
            await Api.Delete($"users/{user.ID}");
            await Load();
        }
        catch (ApiException ex)
        {
            error = ErrorText.Translate(ex.Message);
        }
        busy = false;
    }
}
