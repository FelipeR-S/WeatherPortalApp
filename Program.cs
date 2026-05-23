using MudBlazor.Services;
using WeatherPortalApp.Components;
using WeatherPortalApp.Models.General;
using WeatherPortalApp.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddMudServices();

builder.Services.Configure<ConfigurationModel>(
    builder.Configuration.GetSection(nameof(ConfigurationModel)));

builder.Services.AddOptions<ConfigurationModel>()
    .Bind(builder.Configuration.GetSection(nameof(ConfigurationModel)))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddScoped<LocalStorageService>();
builder.Services.AddHttpClient<WeatherService>();
builder.Services.AddLocalization();

var app = builder.Build();
app.UseStatusCodePagesWithRedirects("/Error/{0}");
app.UseExceptionHandler("/Error", createScopeForErrors: true);
app.UseHsts();

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
