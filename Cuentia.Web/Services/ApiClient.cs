using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

using Cuentia.Shared.DTOs.Auth;
using Cuentia.Shared.Responses;

namespace Cuentia.Web.Services;

/// <summary>
/// Error de la API con un mensaje listo para mostrar.
/// </summary>
public class ApiException(string message) : Exception(message);

/// <summary>
/// Llama a la API de Cuentia con el token de la sesión.
/// </summary>
public class ApiClient(HttpClient http, Session session)
{
    public Task<T> Get<T>(string path) => Send<T>(HttpMethod.Get, path);

    public Task<T> Post<T>(string path, object body) => Send<T>(HttpMethod.Post, path, body);

    public Task<T> Patch<T>(string path, object body) => Send<T>(HttpMethod.Patch, path, body);

    public Task<T> Put<T>(string path, object? body) => Send<T>(HttpMethod.Put, path, body);

    public async Task Delete(string path) => (await Send(HttpMethod.Delete, path, null)).Dispose();

    public async Task Login(LoginUserDto dto)
        => await session.Start((await Post<JWTBearerResponse>("auth/login", dto)).Token);

    private async Task<T> Send<T>(HttpMethod method, string path, object? body = null)
    {
        using var response = await Send(method, path, body);
        return (await response.Content.ReadFromJsonAsync<T>())!;
    }

    private async Task<HttpResponseMessage> Send(HttpMethod method, string path, object? body)
    {
        using var request = new HttpRequestMessage(method, path);
        if (body is not null)
            request.Content = JsonContent.Create(body);
        if (session.Token is not null)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", session.Token);

        HttpResponseMessage response;
        try
        {
            response = await http.SendAsync(request);
        }
        catch (HttpRequestException)
        {
            throw new ApiException("No hay conexión con el servidor. Comprueba tu red e inténtalo otra vez.");
        }

        if (response.IsSuccessStatusCode)
            return response;

        using (response)
        {
            if (response.StatusCode == HttpStatusCode.Unauthorized && session.IsActive)
            {
                await session.End(expired: true);
                throw new ApiException("Tu sesión ha caducado. Vuelve a entrar.");
            }

            throw new ApiException(ErrorText.Translate(await ReadMessage(response)));
        }
    }

    private static async Task<string?> ReadMessage(HttpResponseMessage response)
    {
        try
        {
            return (await response.Content.ReadFromJsonAsync<CatchExceptionResponse>())?.Message;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
