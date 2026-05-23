using Newtonsoft.Json;

namespace WeatherPortalApp.Models.Weather;

public class CurrentWeatherResponse
{
    [JsonProperty("coord")] public Coordinates Coord { get; set; }
    [JsonProperty("weather")] public List<WeatherDescription> Weather { get; set; }
    [JsonProperty("main")] public MainData Main { get; set; }
    [JsonProperty("wind")] public WindData Wind { get; set; }
    [JsonProperty("rain")] public Rain Rain { get; set; } = new Rain();
    [JsonProperty("clouds")] public Clouds Clouds { get; set; }
    [JsonProperty("dt")] public long Dt { get; set; }
    [JsonProperty("sys")] public SysCurrent Sys { get; set; }
    [JsonProperty("name")] public string Name { get; set; }
    [JsonProperty("timezone")] public int Timezone { get; set; }
    [JsonProperty("cod")] public int Code { get; set; }
    [JsonProperty("visibility")] public int Visibility { get; set; }
}

public class Clouds
{
    [JsonProperty("all")] public int All { get; set; }
}
public class Rain
{
    [JsonProperty("1h")] public double Hour_1 { get; set; }
    [JsonProperty("3h")] public double Hour_3 { get; set; }
}