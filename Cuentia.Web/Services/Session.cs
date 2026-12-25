using Cuentia.Shared.DTOs.User;

using Microsoft.JSInterop;

namespace Cuentia.Web.Services;

/// <summary>
/// Sesión de la persona que usa la app. El token se guarda en el navegador para no pedirlo en cada visita.
/// </summary>
public class Session(IJSRuntime js)
{
    private const string Key = "cuentia.token";

    public string? Token { get; private set; }

    /// <summary>
    /// Se rellena al cargar los datos, no al iniciar sesión.
    /// </summary>
    public UserReadDto? User { get; set; }

    public bool IsActive => Token is not null;

    /// <summary>
    /// Verdadero si la sesión terminó sola: la pantalla de entrada lo explica.
    /// </summary>
    public bool Expired { get; private set; }

    public event Action? Ended;

    public async Task Restore() => Token = await js.InvokeAsync<string?>("localStorage.getItem", Key);

    public async Task Start(string token)
    {
        Token = token;
        Expired = false;
        await js.InvokeVoidAsync("localStorage.setItem", Key, token);
    }

    public async Task End(bool expired = false)
    {
        Token = null;
        User = null;
        Expired = expired;
        await js.InvokeVoidAsync("localStorage.removeItem", Key);
        Ended?.Invoke();
    }
}
