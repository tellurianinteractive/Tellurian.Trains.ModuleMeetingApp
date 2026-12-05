using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Tellurian.Trains.MeetingApp.Client;
using Tellurian.Trains.MeetingApp.Client.Extensions;
using Tellurian.Trains.MeetingApp.Client.Services;
using Tellurian.Trains.MeetingApp.Contracts.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddLocalization(options =>
{
    options.ResourcesPath = "Resources";

});


builder.Services.AddContentService();
builder.Services.AddClientServices();
builder.Services.AddClocksService();
builder.Services.AddClockEventsClient();
builder.Services.AddSingleton<LanguageUtility>();

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

var app = builder.Build();
await app.SetDefaultLanguageAsync();
await app.RunAsync();
