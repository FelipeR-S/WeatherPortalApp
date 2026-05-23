using System.ComponentModel.DataAnnotations;

namespace WeatherPortalApp.Models.General;

public class ConfigurationModel
{
    private string _appCachePath;
    private string _weatherBaseApiUrl;
    private string _weatherBaseApiGeoUrl;
    private string _weatherBaseApiKey;

    [Required]
    public string AppCachePath { get => GetCorrectPath(_appCachePath); set => _appCachePath =  value; }
    [Required]
    public string WeatherBaseApiUrl { get => GetCorrectPath(_weatherBaseApiUrl); set => _weatherBaseApiUrl = value; }
    public string WeatherBaseApiGeoUrl { get => GetCorrectPath(_weatherBaseApiGeoUrl); set => _weatherBaseApiGeoUrl = value; }
    [Required]
    public string WeatherBaseApiKey { get => _weatherBaseApiKey; set => _weatherBaseApiKey = value; }

    public string GetCorrectPath(string path) => path.EndsWith("/") ? path : path + "/";
}
