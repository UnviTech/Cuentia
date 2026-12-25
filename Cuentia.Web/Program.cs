using System.Globalization;

using Cuentia.Web;
using Cuentia.Web.Services;

using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var spanish = CultureInfo.GetCultureInfo("es-ES");
CultureInfo.DefaultThreadCurrentCulture = spanish;
CultureInfo.DefaultThreadCurrentUICulture = spanish;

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

// antes de pintar nada se recupera la sesión guardada: así no parpadea la pantalla de entrada
await app.Services.GetRequiredService<Session>().Restore();

await app.RunAsync();
