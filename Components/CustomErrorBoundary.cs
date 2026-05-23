using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace WeatherPortalApp.Components;

public class CustomErrorBoundary : ErrorBoundary
{
    [Inject]
    private NavigationManager Navigation { get; set; } = default!;
    protected override Task OnErrorAsync(Exception exception)
    {
        Console.WriteLine(exception);
        Navigation.NavigateTo("/Error", forceLoad: true);
        return Task.CompletedTask;
    }
}
