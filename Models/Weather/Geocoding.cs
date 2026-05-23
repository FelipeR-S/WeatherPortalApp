using Newtonsoft.Json;

namespace WeatherPortalApp.Models.Weather;

public class GeocodingLocation
{
    [JsonProperty("name")] public string Name { get; set; }
    [JsonProperty("local_names")] public Dictionary<string, string> LocalNames { get; set; }
    [JsonProperty("lat")]
    public double Latitude { get; set; }
    [JsonProperty("lon")]
    public double Longitude { get; set; }
    [JsonProperty("country")] public string Country { get; set; }
    [JsonProperty("state")] public string State { get; set; }
    public DateTime LastUpdate { get; set; }
    public string DisplayName
    {
        get
        {
            if (LocalNames != null && LocalNames.TryGetValue("pt", out var ptName))
                return ptName;
            return Name;
        }
    }
    public string InternalId =>
        $"{Latitude.ToString(System.Globalization.CultureInfo.InvariantCulture)}_{Longitude.ToString(System.Globalization.CultureInfo.InvariantCulture)}";
}
