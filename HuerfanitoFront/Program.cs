using HuerfanitoFront;
using HuerfanitoFront.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// URL de tu API
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("https://huerfanito-back-ctgrcmffeugthyh6.canadacentral-01.azurewebsites.net/")
});

// Repositorio
builder.Services.AddScoped<IRepositorio, Repositorio>();

await builder.Build().RunAsync();