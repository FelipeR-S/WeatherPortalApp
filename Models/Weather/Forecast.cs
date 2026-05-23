using MudBlazor;
using Newtonsoft.Json;

namespace WeatherPortalApp.Models.Weather;

public class ForecastResponse
{
    [JsonProperty("ccd")] public string Code { get; set; }
    [JsonProperty("message")] public int Message { get; set; }
    [JsonProperty("cnt")] public int CNT { get; set; }
    [JsonProperty("list")] public List<ForecastItem> List { get; set; }
    [JsonProperty("city")] public City City { get; set; }
}

public class ForecastItem
{
    [JsonProperty("dt")] public long Dt { get; set; }
    [JsonProperty("main")] public MainData Main { get; set; }
    [JsonProperty("weather")] public List<WeatherDescription> Weather { get; set; }
    [JsonProperty("clouds")] public Clouds Clouds { get; set; }
    [JsonProperty("wind")] public WindData Wind { get; set; }
    [JsonProperty("visibility")] public int Visibility { get; set; }
    [JsonProperty("pop")] public double Pop { get; set; }
    [JsonProperty("rain")] public Rain Rain { get; set; } = new Rain();
    [JsonProperty("sys")] public SysCurrent Sys { get; set; }
    [JsonProperty("dt_txt")] public string DataText { get; set; }
}

public class City
{
    [JsonProperty("name")] public string Name { get; set; }
    [JsonProperty("country")] public string Country { get; set; }
    [JsonProperty("coord")] public Coordinates Coordinates { get; set; }
    [JsonProperty("population")] public int Population { get; set; }
    [JsonProperty("timezone")] public int Timezone { get; set; }
    [JsonProperty("sunrise")] public long Sunrise { get; set; }
    [JsonProperty("sunset")] public long Sunset { get; set; }
}

public class Temperature
{
    [JsonProperty("day")] public double Day { get; set; }
    [JsonProperty("min")] public double Min { get; set; }
    [JsonProperty("max")] public double Max { get; set; }
    [JsonProperty("night")] public double Night { get; set; }
    [JsonProperty("eve")] public double Evening { get; set; }
    [JsonProperty("morn")] public double Morning { get; set; }
}

public class ForecastCharstGroup
{
    public ForecastChartType Active { get; set; } = ForecastChartType.Temperature;
    public IGrouping<DateTime, ForecastItem> Group { get; set; }
    public List<ChartSeries<double>> TemperatureSeries { get; set; }
    public List<ChartSeries<double>> RainSeries { get; set; }
    public List<ChartSeries<double>> HumiditySeries { get; set; }
    public List<ChartSeries<double>> WindSeries { get; set; }
    public string[] Labels { get; set; }
    public LineChartOptions Options { get; set; }
}