using Cuentia.Shared.Resources;

using Microsoft.AspNetCore.Components;

namespace Cuentia.Web.Components;

/// <summary>
/// Eliminar en dos pasos, sin ventanas emergentes.
/// </summary>
public partial class ConfirmDelete
{
    [Parameter, EditorRequired] public string Question { get; set; } = "";
    [Parameter] public string Label { get; set; } = Texts.Delete;
    [Parameter] public string ConfirmLabel { get; set; } = Texts.YesDelete;
    [Parameter] public EventCallback OnConfirm { get; set; }

    private bool asking;
}
