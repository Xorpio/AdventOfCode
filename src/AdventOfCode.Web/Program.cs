using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using AdventOfCode.Web.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<AdventOfCode.Web.App>("#app");

builder.Services.AddScoped<LocalStorageService>();
builder.Services.AddScoped(sp =>
    new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

await builder.Build().RunAsync();
