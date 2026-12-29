using System.Globalization;

using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Cuentia.Web.Components;

/// <summary>
/// Cambia el idioma de la web en este dispositivo.
/// </summary>
public partial class LanguagePicker
{
    [Inject] private IJSRuntime Js { get; set; } = null!;
    [Inject] private NavigationManager Nav { get; set; } = null!;

    // cada uno en su propio idioma: así lo encuentra quien no entiende el que está puesto
    private static readonly (string ID, string Name)[] Languages = [("es", "Español"), ("ca", "Català"), ("en", "English")];

    private static string Current => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

    private async Task Choose(ChangeEventArgs e)
    {
        await Js.InvokeVoidAsync("idioma.poner", e.Value?.ToString());
        // los textos de cada idioma se descargan al arrancar
        Nav.NavigateTo(Nav.Uri, forceLoad: true);
    }
}
