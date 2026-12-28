using Microsoft.AspNetCore.Components;

namespace Cuentia.Web.Components;

/// <summary>
/// Campo de contraseña con un botón para verla mientras se escribe.
/// </summary>
public partial class PasswordField
{
    [Parameter] public string Value { get; set; } = "";
    [Parameter] public EventCallback<string> ValueChanged { get; set; }

    /// <summary>
    /// Indica al gestor de contraseñas si debe rellenar la guardada o proponer una nueva.
    /// </summary>
    [Parameter, EditorRequired] public string Autocomplete { get; set; } = "";
    [Parameter] public int? MinLength { get; set; }
    [Parameter] public string? DescribedBy { get; set; }

    private bool visible;
}
