using Cuentia.Shared.DTOs.ExpensesGroup;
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
    private string name = "";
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
            await Store.LoadGroups();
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
            var group = await Api.Post<ExpensesGroupReadDto>("expenses-groups",
                new ExpensesGroupCreateDto { Name = name, Description = name, CategoryID = categoryID });
            await Store.LoadGroups();
            Nav.NavigateTo($"grupos/{group.ID}");
        }
        catch (ApiException ex)
        {
            error = ex.Message;
        }
        busy = false;
    }

    private async Task Accept(GroupInvitationReadDto x)
    {
        busy = true;
        listError = null;
        try
        {
            await Api.Post<ExpensesGroupReadDto>($"expenses-groups/{x.ExpensesGroupID}/join", new { });
            await Store.LoadGroups();
            Nav.NavigateTo($"grupos/{x.ExpensesGroupID}");
        }
        catch (ApiException ex)
        {
            listError = ex.Message;
        }
        busy = false;
    }

    private async Task Reject(GroupInvitationReadDto x)
    {
        listError = null;
        try
        {
            await Api.Delete($"expenses-groups/{x.ExpensesGroupID}/members/{Session.User!.ID}");
            await Store.LoadGroups();
        }
        catch (ApiException ex)
        {
            listError = ex.Message;
        }
    }

    public void Dispose() => Composer.Saved -= Refresh;
}
