using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using WeatherPortalApp.Global;
using WeatherPortalApp.Resources;
namespace WeatherPortalApp.Models.Weather;

public enum MeasureType
{
    C = 0,
    F = 1,
}

public enum ForecastChartType
{
    [Display(Name = AppResourcesKeys.Weather.Temperature, ResourceType = typeof(SharedResources))]
    Temperature,
    [Display(Name = AppResourcesKeys.UI.Precipitation, ResourceType = typeof(SharedResources))]
    Rain,
    [Display(Name = AppResourcesKeys.Weather.WindSpeed, ResourceType = typeof(SharedResources))]
    Wind,
    [Display(Name = AppResourcesKeys.Weather.Humidity, ResourceType = typeof(SharedResources))]
    Humidity
}