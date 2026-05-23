using Newtonsoft.Json;

namespace WeatherPortalApp.Models.Weather;

public class Coordinates
{
    [JsonProperty("lat")]
    public double Latitude { get; set; }
    [JsonProperty("lon")]
    public double Longitude { get; set; }
    public bool UpdateLastVisited { get; set; } = true;
}

public class WeatherDescription
{
    [JsonProperty("id")] public int Id { get; set; }
    [JsonProperty("main")] public string Main { get; set; }
    [JsonProperty("description")] public string Description { get; set; }
    [JsonProperty("icon")] public string Icon { get; set; }
    public string GetWeatherEmoji()
    {
        return Icon switch
        {
            "01d" => "☀️",    // Céu limpo dia
            "01n" or "02n" => "🌙",    // Céu limpo noite
            "02d" => "🌤️",    // Poucas nuvens dia
            "03d" or "03n" or "04d" or "04n" => "☁️",  // Nuvens dispersas
            "09d" or "09n" or "10d" or "10n" => "🌧️",  // Chuva/Garoa
            "11d" or "11n" => "⛈️",  // Tempestade
            "13d" or "13n" => "❄️",  // Neve
            "50d" or "50n" => "🌫️",  // Névoa
            _ => "🌡️"          // Padrão
        };
    }
    public string GetWeatherGradient()
    {
        return Icon switch
        {
            "01d" => "#35B5F0, #0A8CCE, #1060AA",
            "01n" => "#313A4D, #1E1E48, #06091E",
            "02d" => "#7594DD, #2558DC, #1C4EB7",
            "02n" => "#202840, #1E1C4A, #080B22",
            "03d" or "04d" or "50d" => "#7594DD, #2558DC, #4e5d72",  // Nuvens dispersas
            "03n" or "04n" or "50n" => "#566173, #243042, #131C2E",  // Nuvens dispersas
            "09d" or "10d" => "#67A5F8, #2558DC, #1E3187",  // Chuva/Garoa
            "09n" or "10n" => "#2A408E, #2F3082, #181D41",  // Chuva/Garoa
            "11d" => "#5B677B, #2558DC, #1C4EB7",  // Tempestade
            "11n" => "#5B677B, #34347D, #191A4C",  // Tempestade
            "13d" => "#DDF0FE, #2558DC, #51637C",  // Neve
            "13n" => "#181D41, #34347D, #51637C",  // Neve
            _ => "#c9d2de, #566173"          // Padrão
        };
    }
}

public class MainData
{
    [JsonProperty("temp")] public double Temp { get; set; }
    [JsonProperty("feels_like")] public double FeelsLike { get; set; }
    [JsonProperty("temp_min")] public double TempMin { get; set; }
    [JsonProperty("temp_max")] public double TempMax { get; set; }
    [JsonProperty("pressure")] public int Pressure { get; set; }
    [JsonProperty("humidity")] public int Humidity { get; set; }
}

public class WindData
{
    [JsonProperty("speed")] public double Speed { get; set; }
    [JsonProperty("deg")] public int Deg { get; set; }
    [JsonProperty("gust")] public double? Gust { get; set; }
}

public class SysCurrent
{
    [JsonProperty("country")] public string Country { get; set; }
    [JsonProperty("sunrise")] public long Sunrise { get; set; }
    [JsonProperty("sunset")] public long Sunset { get; set; }
}