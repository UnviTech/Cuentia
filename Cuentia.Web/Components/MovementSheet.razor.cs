using Cuentia.Shared.DTOs.Common;
using Cuentia.Web.Services;

using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Cuentia.Web.Components;

/// <summary>
/// La hoja de apuntar. Hay una sola, en MainLayout, y se abre con Composer desde cualquier pantalla.
/// </summary>
public partial class MovementSheet : IDisposable
{
    [Inject] private Composer Composer { get; set; } = null!;
    [Inject] private Store Store { get; set; } = null!;
    [Inject] private IJSRuntime Js { get; set; } = null!;

    private ElementReference dialog;
    private SheetMode mode;
    private MovementReadDto? editing;
    private int? groupID;
    private int opening;
    private bool open, showPending;
    private string? done;

    protected override void OnInitialized() => Composer.Opened += Open;

    private void Open(SheetMode purpose, MovementReadDto? movement, int? group)
    {
        (mode, editing, groupID) = (purpose, movement, group);
        opening++;
        open = showPending = true;
        done = null;
        StateHasChanged();
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        // se abre cuando el formulario ya está pintado: así el foco va al importe
        if (!showPending)
            return;
        showPending = false;
        await Js.InvokeVoidAsync("hoja.abrir", dialog);
    }

    private async Task Closed()
    {
        // el aviso llega tarde: si ya se ha vuelto a abrir, es del cierre anterior
        if (!showPending && !await Js.InvokeAsync<bool>("hoja.abierta", dialog))
            open = false;
    }

    private async Task Close() => await Js.InvokeVoidAsync("hoja.cerrar", dialog);

    private async Task Done(string message)
    {
        await Close();
        await Composer.NotifySaved();

        done = message;
        StateHasChanged();
        await Task.Delay(4000);
        if (done == message)
            done = null;
    }

    public void Dispose() => Composer.Opened -= Open;
}
