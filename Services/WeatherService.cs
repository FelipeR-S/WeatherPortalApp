using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using WeatherPortalApp.Global;
using WeatherPortalApp.Models.General;
using WeatherPortalApp.Models.Weather;

namespace WeatherPortalApp.Services;

public class WeatherService
{
    readonly HttpClient _client;
    readonly ConfigurationModel _config;
    public WeatherService(HttpClient client, IOptions<ConfigurationModel> config)
    {
        _client = client;
        _config = config.Value;
    }
    
    public async Task<ForecastResponse?> GetForecast(string lat, string lon, string lang)
    {
        var search = $"forecast?lat={lat}&lon={lon}&appid={_config.WeatherBaseApiKey}&lang={lang}";
        var message = new HttpRequestMessage(HttpMethod.Get, _config.WeatherBaseApiUrl + search);
        var result = await _client.SendAsync(message);
        if (!result.IsSuccessStatusCode)
            throw new Exception($"{result.StatusCode}");

        var jsonData = await result.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<ForecastResponse>(jsonData);
    }

    public async Task<CurrentWeatherResponse?> GetCurrentWeather(string lat, string lon, string lang)
    {
        var search = $"weather?lat={lat}&lon={lon}&appid={_config.WeatherBaseApiKey}&lang={lang}";
        var message = new HttpRequestMessage(HttpMethod.Get, _config.WeatherBaseApiUrl + search);
        var result = await _client.SendAsync(message);
        if (!result.IsSuccessStatusCode)
            throw new Exception($"{result.StatusCode}");

        var jsonData = await result.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<CurrentWeatherResponse>(jsonData);
    }

    public async Task<List<GeocodingLocation>?> GetGeocodeByCityName(string cityName, int limit = 5)
    {
        var encodedCity = Uri.EscapeDataString(cityName);
        var search = $"direct?q={encodedCity}&limit={limit}&appid={_config.WeatherBaseApiKey}";
        var message = new HttpRequestMessage(HttpMethod.Get, _config.WeatherBaseApiGeoUrl + search);
        var result = await _client.SendAsync(message);
        if (!result.IsSuccessStatusCode)
            return new List<GeocodingLocation>();

        var jsonData = await result.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<List<GeocodingLocation>>(jsonData);
    }

    public async Task<List<GeocodingLocation>?> GetCityByGeocode(string lat, string lon)
    {
        var search = $"reverse?lat={lat}&lon={lon}&limit={1}&appid={_config.WeatherBaseApiKey}";
        var message = new HttpRequestMessage(HttpMethod.Get, _config.WeatherBaseApiGeoUrl + search);
        var result = await _client.SendAsync(message);
        if (!result.IsSuccessStatusCode) 
            return new List<GeocodingLocation>();

        var jsonData = await result.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<List<GeocodingLocation>>(jsonData);
    }
}
