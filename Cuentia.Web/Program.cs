using System.Globalization;

using Cuentia.Web;
using Cuentia.Web.Services;

using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.JSInterop;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var apiUrl = builder.Configuration["Api:BaseUrl"]
    ?? throw new InvalidOperationException("Falta 'Api:BaseUrl' en wwwroot/appsettings.json.");

builder.Services.AddScoped(_ => new HttpClient { BaseAddress = new Uri($"{apiUrl.TrimEnd('/')}/api/") });
builder.Services.AddScoped<Session>();
builder.Services.AddScoped<ApiClient>();
builder.Services.AddScoped<Store>();
builder.Services.AddScoped<Composer>();

var app = builder.Build();

// antes de RunAsync, que es quien descarga los textos del idioma elegido
var culture = CultureInfo.GetCultureInfo(await app.Services.GetRequiredService<IJSRuntime>().InvokeAsync<string>("idioma.actual") switch
{
    "en" => "en-GB",
    "ca" => "ca-ES",
    _ => "es-ES"
});
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;

// antes de pintar nada se recupera la sesión guardada: así no parpadea la pantalla de entrada
await app.Services.GetRequiredService<Session>().Restore();

await app.RunAsync();
