using Cuentia.Shared.DTOs.Account;
using Cuentia.Web.Services;

using Microsoft.AspNetCore.Components;

namespace Cuentia.Web.Pages;

public partial class Accounts
{
    [Inject] private ApiClient Api { get; set; } = null!;
    [Inject] private Store Store { get; set; } = null!;

    private bool adding;
    private int open;
    private string? error;

    private void Close()
    {
        adding = false;
        open = 0;
    }

    private async Task Remove(AccountReadDto x)
    {
        try
        {
            await Api.Delete($"accounts/{x.ID}");
            await Store.LoadAccounts();
            Close();
        }
        catch (ApiException ex)
        {
            error = ex.Message;
        }
    }
}
