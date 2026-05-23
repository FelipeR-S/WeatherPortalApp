using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Microsoft.JSInterop;
using MudBlazor;
using System.Globalization;
using WeatherPortalApp.Components.CustomComponents;
using WeatherPortalApp.Global;
using WeatherPortalApp.Models.Weather;
using WeatherPortalApp.Services;
using static WeatherPortalApp.Global.AppConstValues;

namespace WeatherPortalApp.Components.Pages;

public partial class Weather
{
    [Inject] IStringLocalizer<Resources.SharedResources> Loc { get; set; } = default!;
    [Inject] WeatherService Service { get; set; } = default!;
    [Inject] ISnackbar Snackbar { get; set; } = default!;
    [Inject] LocalStorageService LocalStorage { get; set; } = default!;
    [Inject] IJSRuntime JS { get; set; } = default!;

    MapComponent? _objRef;
    GeocodingLocation? Location;
    CurrentWeatherResponse? Model = null;
    ForecastResponse? ModelForecast = null;
    MeasureType TypeParam = MeasureType.C;
    List<GeocodingLocation> LastVisited = new List<GeocodingLocation>();
    List<GeocodingLocation> Favorite = new List<GeocodingLocation>();
    bool IsForecast { get; set; }

    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();
        TypeParam = await LocalStorage.GetItemAsync<MeasureType>(LocalStorageKeys.MeasureType);
        LastVisited = (await LocalStorage.GetItemAsync<List<GeocodingLocation>>(LocalStorageKeys.LastVisited)) ?? new List<GeocodingLocation>();
        Favorite = (await LocalStorage.GetItemAsync<List<GeocodingLocation>>(LocalStorageKeys.FavoriteLocations)) ?? new List<GeocodingLocation>();
        var cultureName = await LocalStorage.GetItemAsync<string>(LocalStorageKeys.Language);
        ChangeCulture(new CultureInfo(!string.IsNullOrEmpty(cultureName) ? cultureName : "pt-BR"));
    }

    public string ReverseString(string s)
    {
        char[] chars = s.ToCharArray();
        int l = 0, r = s.Length - 1;
        while (l < r)
        {
            char temp = chars[l];
            chars[l] = chars[r];
            chars[r] = temp;

            l++;
            r--;
        }

        return new string(chars);
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        await base.OnAfterRenderAsync(firstRender);
        if (firstRender)
            await StartWeather();
    }

    private async Task StartWeather()
    {
        if (LastVisited?.Any() != true)
            LastVisited = (await LocalStorage.GetItemAsync<List<GeocodingLocation>>(LocalStorageKeys.LastVisited)) ?? new List<GeocodingLocation>();

        double latitude = -23.5505;
        double longitude = -46.6333;
        if (LastVisited?.Any() == true)
        {
            latitude = LastVisited.First().Latitude; 
            longitude = LastVisited.First().Longitude;
        }

        await HandleMapSelection(new Coordinates()
        {
            Latitude = latitude,
            Longitude = longitude,
            UpdateLastVisited = false
        });
        await JS.InvokeVoidAsync(JSKeys.UpdateMapLocation, latitude, longitude);
    }

    private void ChangeCulture(CultureInfo newCulture)
    {
        if (CultureInfo.CurrentCulture.Name != newCulture.Name)
        {
            CultureInfo.DefaultThreadCurrentCulture = newCulture;
            CultureInfo.DefaultThreadCurrentUICulture = newCulture;
            CultureInfo.CurrentCulture = newCulture;
            CultureInfo.CurrentUICulture = newCulture;
        }
    }

    private async Task<IEnumerable<GeocodingLocation>> SearchCities(string value, CancellationToken token)
    {
        if (string.IsNullOrEmpty(value) || value.Length < 3)
            return new List<GeocodingLocation>();
        try
        {
            var data = await Service.GetGeocodeByCityName(value);
            return data ?? new List<GeocodingLocation>();
        }
        catch (Exception)
        {
            Snackbar.Add(Loc[AppResourcesKeys.UI.CityNotFound], Severity.Warning);
            return new List<GeocodingLocation>();
        }
    }

    private async Task HandleMapSelection(Coordinates coord)
    {
        try
        {
            var lat = coord.Latitude.ToString(CultureInfo.InvariantCulture);
            var lon = NormalizeLongitude(coord.Longitude).ToString(CultureInfo.InvariantCulture);
            var locations = await Service.GetCityByGeocode(lat, lon);
            if (locations?.Any() == true)
            {
                await SearchModel(locations.First());
                if (coord.UpdateLastVisited)
                    await AddLastVisited(Location!);
                StateHasChanged();
            }
        }
        catch (Exception)
        {
            Snackbar.Add(Loc[AppResourcesKeys.UI.CityNotFound], Severity.Warning);
        }
    }

    private async Task SearchWeather(GeocodingLocation location)
    {
        try
        {
            await SearchModel(location);
            await AddLastVisited(location);
            StateHasChanged();
            await JS.InvokeVoidAsync(JSKeys.UpdateMapLocation, location.Latitude, location.Longitude);
        }
        catch (Exception)
        {
            Snackbar.Add(Loc[AppResourcesKeys.UI.CityNotFound], Severity.Warning);
        }
    }

    public double NormalizeLongitude(double lon)
    {
        double n = (lon + 180) % 360;
        if (n < 0) n += 360;
        return n - 180;
    }

    private async Task AddLastVisited(GeocodingLocation geocodingLocation)
    {
        geocodingLocation.LastUpdate = DateTime.Now;
        if (LastVisited.Any(x => x.InternalId == geocodingLocation.InternalId))
            LastVisited = LastVisited.Where(x => x.InternalId != geocodingLocation.InternalId).ToList();

        LastVisited.Add(geocodingLocation);
        LastVisited = LastVisited.OrderByDescending(x => x.LastUpdate).Take(5).ToList();
        await LocalStorage.SetItemAsync(LocalStorageKeys.LastVisited, LastVisited);
    }

    private async Task SearchModel(GeocodingLocation location)
    {
        Location = location;
        Model = await Service.GetCurrentWeather(
            Location.Latitude.ToString(CultureInfo.InvariantCulture), 
            Location.Longitude.ToString(CultureInfo.InvariantCulture), 
            CultureInfo.CurrentCulture.IetfLanguageTag);
        ModelForecast = await Service.GetForecast(
            Location.Latitude.ToString(CultureInfo.InvariantCulture),
            Location.Longitude.ToString(CultureInfo.InvariantCulture),
            CultureInfo.CurrentCulture.IetfLanguageTag);
        StateHasChanged();
    }

    public void HandleCultureUpdated() => StateHasChanged();
}
