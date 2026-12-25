using Cuentia.Shared.DTOs.ExpensesGroup;
using Cuentia.Shared.DTOs.User;
using Cuentia.Web.Services;

using Microsoft.AspNetCore.Components;

namespace Cuentia.Web.Pages;

public partial class Groups : IDisposable
{
    [Inject] private ApiClient Api { get; set; } = null!;
    [Inject] private Store Store { get; set; } = null!;
    [Inject] private Session Session { get; set; } = null!;
    [Inject] private Composer Composer { get; set; } = null!;
    [Inject] private NavigationManager Nav { get; set; } = null!;

    private ExpensesGroupReadWithRelationsDto[] groups = [];
    private string name = "", email = "";
    private int categoryID;
    private bool busy;
    private string? error, listError;

    protected override async Task OnInitializedAsync()
    {
        categoryID = Store.Categories[0].ID;
        Composer.Saved += Refresh;
        await Load();
    }

    private async Task Load()
    {
        listError = null;
        try
        {
            groups = await Task.WhenAll(Store.Groups.Select(x => Api.Get<ExpensesGroupReadWithRelationsDto>($"expenses-groups/{x.ID}/relations")));
        }
        catch (ApiException ex)
        {
            listError = ex.Message;
        }
    }

    private async Task Refresh()
    {
        await Load();
        StateHasChanged();
    }

    private async Task Create()
    {
        busy = true;
        error = null;
        try
        {
            var guest = await Api.Get<UserReadDto>($"users/search?email={Uri.EscapeDataString(email.Trim())}");
            var group = await Api.Post<ExpensesGroupReadDto>("expenses-groups",
                new ExpensesGroupCreateDto { Name = name, Description = name, GuestID = guest.ID, CategoryID = categoryID });
            await Store.LoadGroups();
            Nav.NavigateTo($"grupos/{group.ID}");
        }
        catch (ApiException ex)
        {
            error = ex.Message;
        }
        busy = false;
    }

    public void Dispose() => Composer.Saved -= Refresh;
}
