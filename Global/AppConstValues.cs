namespace WeatherPortalApp.Global;

public static class AppConstValues
{
    public static class JSKeys
    {
        public const string UpdateMapLocation = "updateMapLocation";
        public const string InitMap = "initMap";
        public const string LocalStorageGet = "localStorage.getItem";
        public const string LocalStorageSet = "localStorage.setItem";
        public const string LocalStorageRemove = "localStorage.removeItem";
    }
    public static class LocalStorageKeys
    {
        public const string Language = "Language";
        public const string MeasureType = "MeasureType";
        public const string LastVisited = "LastVisited";
        public const string FavoriteLocations = "FavoriteLocations";
        public const string ThemeProvider = "ThemeProvider";
    }
    public static class CustomIconsSVG
    {
        public const string Thermometer = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\" class=\"lucide lucide-thermometer h-5 w-5\" aria-hidden=\"true\"><path d=\"M14 4v10.54a4 4 0 1 1-4 0V4a2 2 0 0 1 4 0Z\"></path></svg>";
        public const string Humidity = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\" class=\"lucide lucide-droplets h-5 w-5\" aria-hidden=\"true\"><path d=\"M7 16.3c2.2 0 4-1.83 4-4.05 0-1.16-.57-2.26-1.71-3.19S7.29 6.75 7 5.3c-.29 1.45-1.14 2.84-2.29 3.76S3 11.1 3 12.25c0 2.22 1.8 4.05 4 4.05z\"></path><path d=\"M12.56 6.6A10.97 10.97 0 0 0 14 3.02c.5 2.5 2 4.9 4 6.5s3 3.5 3 5.5a6.98 6.98 0 0 1-11.91 4.97\"></path></svg>";
        public const string Wind = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\" class=\"lucide lucide-wind h-5 w-5\" aria-hidden=\"true\"><path d=\"M12.8 19.6A2 2 0 1 0 14 16H2\"></path><path d=\"M17.5 8a2.5 2.5 0 1 1 2 4H2\"></path><path d=\"M9.8 4.4A2 2 0 1 1 11 8H2\"></path></svg>";
        public const string Pressure = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\" class=\"lucide lucide-gauge h-5 w-5\" aria-hidden=\"true\"><path d=\"m12 14 4-4\"></path><path d=\"M3.34 19a10 10 0 1 1 17.32 0\"></path></svg>";
        public const string Cloud = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\" class=\"lucide lucide-cloud h-5 w-5\" aria-hidden=\"true\"><path d=\"M17.5 19H9a7 7 0 1 1 6.71-9h1.79a4.5 4.5 0 1 1 0 9Z\"></path></svg>";
        public const string Rain = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\" class=\"lucide lucide-cloud-rain h-5 w-5\" aria-hidden=\"true\"><path d=\"M4 14.899A7 7 0 1 1 15.71 8h1.79a4.5 4.5 0 0 1 2.5 8.242\"></path><path d=\"M16 14v6\"></path><path d=\"M8 14v6\"></path><path d=\"M12 16v6\"></path></svg>";
        public const string Visibility = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\" class=\"lucide lucide-eye h-5 w-5\" aria-hidden=\"true\"><path d=\"M2.062 12.348a1 1 0 0 1 0-.696 10.75 10.75 0 0 1 19.876 0 1 1 0 0 1 0 .696 10.75 10.75 0 0 1-19.876 0\"></path><circle cx=\"12\" cy=\"12\" r=\"3\"></circle></svg>";
        public const string Sunrise = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\" class=\"lucide lucide-sunrise h-5 w-5\" aria-hidden=\"true\"><path d=\"M12 2v8\"></path><path d=\"m4.93 10.93 1.41 1.41\"></path><path d=\"M2 18h2\"></path><path d=\"M20 18h2\"></path><path d=\"m19.07 10.93-1.41 1.41\"></path><path d=\"M22 22H2\"></path><path d=\"m8 6 4-4 4 4\"></path><path d=\"M16 18a4 4 0 0 0-8 0\"></path></svg>";
        public const string Sunset = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"24\" height=\"24\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\" class=\"lucide lucide-sunset h-5 w-5\" aria-hidden=\"true\"><path d=\"M12 10V2\"></path><path d=\"m4.93 10.93 1.41 1.41\"></path><path d=\"M2 18h2\"></path><path d=\"M20 18h2\"></path><path d=\"m19.07 10.93-1.41 1.41\"></path><path d=\"M22 22H2\"></path><path d=\"m16 6-4 4-4-4\"></path><path d=\"M16 18a4 4 0 0 0-8 0\"></path></svg>";
    }
}

public static class AppResourcesKeys
{
    public static class Aqi
    {
        public const string Good = "Aqi_Good";
        public const string Reasonable = "Aqi_Reasonable";
        public const string Moderate = "Aqi_Moderate";
        public const string Poor = "Aqi_Poor";
        public const string VeryPoor = "Aqi_VeryPoor";
        public const string Unknown = "Aqi_Unknown";
    }

    public static class Weather
    {
        public const string Temperature = "Cond_Temperature";
        public const string Humidity = "Cond_Humidity";
        public const string WindSpeed = "Cond_WindSpeed";
        public const string FeelsLike = "Cond_FeelsLike";
        public const string Pressure = "Cond_Pressure";
        public const string Visibility = "Cond_Visibility";
        public const string Sunrise = "Cond_Sunrise";
        public const string Sunset = "Cond_Sunset";
        public const string RainProbability = "Cond_RainProbability";
    }

    public static class UI
    {
        public const string SearchPlaceholder = "UI_SearchPlaceholder";
        public const string LastUpdated = "UI_LastUpdated";
        public const string LastVisited = "LastVisited";
        public const string ForecastNextHours = "UI_ForecastNextHours";
        public const string Forecast5Days = "UI_Forecast5Days";
        public const string ForecastTitle = "UI_ForecastTitle";
        public const string CityNotFound = "UI_CityNotFound";
        public const string Loading = "UI_Loading";
        public const string Settings = "UI_Settings"; 
        public const string Weather = "Weather";
        public const string SearchCity = "SearchCity";
        public const string AddToFavorites = "AddToFavorites";
        public const string Favorited = "Favorited";
        public const string MapClickHint = "MapClickHint";
        public const string NoLocationFound = "NoLocationFound";
        public const string Forecast = "Forecast";
        public const string FeelsLike = "FeelsLike";
        public const string MinTemp = "MinTemp";
        public const string MaxTemp = "MaxTemp";
        public const string Humidity = "Humidity";
        public const string Wind = "Wind";
        public const string Pressure = "Pressure";
        public const string CloudCover = "CloudCover";
        public const string Precipitation = "Precipitation";
        public const string Visibility = "Visibility";
        public const string Sunrise = "Sunrise";
        public const string Sunset = "Sunset";
        public const string Hours = "Hours";
        public const string ReturnBtn = "ReturnBtn";
        public const string ErrorNotFoundTitle = "Error404Title";
        public const string ErrorNotFoundTitleMessage = "Error404MsgTitle";
        public const string ErrorNotFoundDescription = "Error404Desc";
        public const string ErrorServerTitle = "Error500Title";
        public const string ErrorServerTitleMessage = "Error500MsgTitle";
        public const string ErrorServerDescription = "Error500Desc";
    }
}
