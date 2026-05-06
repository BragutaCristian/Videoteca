using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Videoteca.Web;
using Videoteca.Web.Services;
using Videoteca.WEB;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("https://localhost:7164/")
});

builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<AuthService>();

await builder.Build().RunAsync();