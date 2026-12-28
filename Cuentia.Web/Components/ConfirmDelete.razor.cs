using Microsoft.AspNetCore.Components;

namespace Cuentia.Web.Components;

/// <summary>
/// Eliminar en dos pasos, sin ventanas emergentes.
/// </summary>
public partial class ConfirmDelete
{
    [Parameter, EditorRequired] public string Question { get; set; } = "";
    [Parameter] public string Label { get; set; } = "Eliminar";
    [Parameter] public string ConfirmLabel { get; set; } = "Sí, eliminar";
    [Parameter] public EventCallback OnConfirm { get; set; }

    private bool asking;
}
