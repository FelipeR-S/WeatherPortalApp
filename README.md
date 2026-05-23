# 🌦️ Weather Portal App

A weather forecast application built with ASP.NET Core Blazor Interactive Server using MudBlazor and OpenWeatherMap integration.

---

# ✨ Features

## 🌍 Internationalization

* Support for:
  * English (US)
  * Portuguese (Brazil)
* Localization using `IStringLocalizer`
* Shared resource localization system
* Dynamic language switching
* Language preference persisted in LocalStorage

---

## 🎨 Themes

* Light theme
* Dark theme
* Dynamic theme switching
* User preference automatically saved in browser storage

---

## 🌡️ Measurement System

Support for:

* Metric system
* Imperial system

Conversions applied to:

* Temperature
* Wind speed
* Visibility
* Rain
* Pressure

---

## 🔎 Location Search

The application allows searching locations through:

### 🗺️ Interactive Map

* Click directly on the map
* Automatic reverse geocoding

### ⌨️ Autocomplete Search

* Search by city name
* Real-time suggestions

---

## ⭐ Favorites

* Save favorite cities
* Remove favorites
* Persisted in LocalStorage

---

## 🕘 Recently Visited

* Automatic search history
* Stores the last 5 visited locations
* Local persistence

---

## 📈 Forecast

Weather forecast for the next 4 to 5 days including:

* Maximum and minimum temperatures
* Rain probability
* Cloud coverage
* Wind information
* Feels-like temperature

### 📊 Interactive Charts

Dynamic chart visualization using:

* MudChart
* MudExpansionPanels
* Custom tooltips

Available chart metrics:

* Temperature
* Humidity
* Wind
* Rain
* Pressure
* Cloud coverage

---

## 🌤️ Weather Information

The application displays:

* Current temperature
* Feels-like temperature
* Minimum and maximum temperatures
* Humidity
* Atmospheric pressure
* Wind speed
* Cloud coverage
* Precipitation
* Visibility
* Sunrise time
* Sunset time

---

## ⚠️ Error Handling

* Custom error page
* Global ErrorBoundary
* API failure handling

---

# 🛠️ Technologies Used

* ASP.NET Core Blazor Interactive Server
* MudBlazor
* OpenWeatherMap API
* LocalStorage
* Leaflet.js
* Newtonsoft.Json

---

# 🔑 Configuration

Configure the `appsettings.json` file:

```json
{
  "AppCachePath": "E:\\Cache",
  "WeatherBaseApiUrl": "https://api.openweathermap.org/data/2.5/",
  "WeatherBaseApiGeoUrl": "http://api.openweathermap.org/geo/1.0/",
  "WeatherBaseApiKey": "YOUR_API_KEY"
}
```

---

# ▶️ Running the Project

## 1. Clone the repository

```bash
git clone YOUR_REPOSITORY
```

---

## 2. Configure the API Key

Create an account at:

https://openweathermap.org/

And add your API key to `appsettings.json`.

---

## 3. Run the project

```bash
dotnet run
```

---

# 📦 Main Structure

## Services

Responsible for API communication:

* WeatherService

## Resources

Localization files:

* SharedResources.en-US.resx
* SharedResources.pt-BR.resx

## Components

Reusable UI components:

* Forecast
* Weather Cards
* Theme Selector
* Culture Selector

---

# 💾 Local Persistence

The application automatically stores:

* Theme preference
* Language
* Measurement system
* Favorite locations
* Recently visited locations

Using browser LocalStorage.

---

# 🌐 APIs Used

## OpenWeatherMap

* Current Weather API
* Forecast API
* Geocoding API
* Reverse Geocoding API

https://openweathermap.org/api

---

# 📸 UI/UX

Responsive interface built with:

* MudGrid
* MudPaper
* MudExpansionPanels
* MudChart
* Material Design principles

---

# 📄 License

This project is licensed under the MIT License.
