using Microsoft.JSInterop;
using WeatherPortalApp.Global;

namespace WeatherPortalApp.Services;

public class LocalStorageService
{
    private readonly IJSRuntime _js;

    public LocalStorageService(IJSRuntime js)
    {
        _js = js;
    }

    public async Task SetItemAsync<T>(string key, T value)
    {
        try
        {
            var json = System.Text.Json.JsonSerializer.Serialize(value);
            await _js.InvokeVoidAsync(AppConstValues.JSKeys.LocalStorageSet, key, json);
        }
        catch { }
    }

    public async Task<T?> GetItemAsync<T>(string key)
    {
        T? value = default;
        try
        {
            var json = await _js.InvokeAsync<string>(AppConstValues.JSKeys.LocalStorageGet, key);
            if (json == null) return default;
            value = System.Text.Json.JsonSerializer.Deserialize<T>(json);

        }
        catch { }
        return value;

    }

    public async Task RemoveItemAsync(string key)
    {
        try
        {
            await _js.InvokeVoidAsync(AppConstValues.JSKeys.LocalStorageRemove, key);
        }
        catch { }
    }
}
