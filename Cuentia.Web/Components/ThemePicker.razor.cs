using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace Cuentia.Web.Components;

public partial class ThemePicker
{
    [Inject] private IJSRuntime Js { get; set; } = null!;

    private static readonly (string ID, string Name)[] Themes =
    [
        ("original", "Original"),
        ("verbena", "Verbena"),
        ("sandia", "Sandía"),
        ("piscina", "Piscina"),
        ("naranjada", "Naranjada"),
        ("bosque", "Bosque")
    ];

    private ElementReference dialog;
    private string? current;

    private async Task Open()
    {
        current = await Js.InvokeAsync<string>("tema.actual");
        await Js.InvokeVoidAsync("hoja.abrir", dialog);
    }

    private async Task Choose(string id, MouseEventArgs e)
    {
        current = id;
        await Js.InvokeVoidAsync("tema.poner", id, e.ClientX, e.ClientY);
    }

    private async Task Close() => await Js.InvokeVoidAsync("hoja.cerrar", dialog);
}
