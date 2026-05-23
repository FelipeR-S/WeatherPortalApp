using System.Globalization;
using WeatherPortalApp.Models.Weather;

namespace WeatherPortalApp.Global
{
    public static class AppFunctions
    {
        public static int GetCurrentTemp(double current, MeasureType type)
        {
            return type == MeasureType.C
            ? GetCelsius(current)
            : GetFahrenheit(current);
        }

        public static DateTimeOffset GetDateTime(long time, int timezone)
        {
            var utcDateTime = DateTimeOffset.FromUnixTimeSeconds(time);
            var offset = TimeSpan.FromSeconds(timezone);
            var dataLocalDaCidade = utcDateTime.ToOffset(offset);
            return dataLocalDaCidade;
        }

        public static string GetRain(double current, MeasureType type)
        {
            double multiplier = type == MeasureType.C ? 1.0 : 0.03937;
            string unit = type == MeasureType.C ? " mm" : " in";
            double rain = current * multiplier;
            return rain % 1 != 0
                ? rain.ToString("N1", CultureInfo.CurrentCulture) + unit
                : rain.ToString("N0") + unit;
        }

        public static double GetRainValue(double current, MeasureType type)
            => current * (type == MeasureType.C ? 1.0 : 0.03937);

        public static string GetVisibility(int current, MeasureType type)
        {
            double multiplier = type == MeasureType.C ? 1000.0 : 1609.34;
            string unit = type == MeasureType.C ? " km" : " mi";
            double visibility = current / multiplier;
            return visibility % 1 != 0
                ? visibility.ToString("N1", CultureInfo.CurrentCulture) + unit
                : visibility.ToString("N0") + unit;
        }

        public static double GetVisibilityValue(int current, MeasureType type)
            => current / (type == MeasureType.C ? 1000.0 : 1609.34);

        public static string GetPressure(int current, MeasureType type)
        {
            double multiplier = type == MeasureType.C ? 1.0 : 0.02953;
            string unit = type == MeasureType.C ? " hPa" : " inHg";
            double pressure = current * multiplier;
            return pressure % 1 != 0
                ? pressure.ToString("N1", CultureInfo.CurrentCulture) + unit
                : pressure.ToString("N0") + unit;
        }

        public static double GetPressureValue(int current, MeasureType type)
            => (type == MeasureType.C ? 1.0 : 0.02953) * current;

        public static string GetWind(double current, MeasureType type)
        {
            var wind = type == MeasureType.C ? current * 3.6 : (current * 3.6) * 0.621371;
            string unit = type == MeasureType.C ? " km/h" : " mph";
            return wind % 1 != 0
                ? wind.ToString("N1", CultureInfo.CurrentCulture) + unit
                : wind.ToString("N0") + unit;
        }

        public static double GetWindValue(double current, MeasureType type)
            => type == MeasureType.C ? current * 3.6 : (current * 3.6) * 0.621371;

        private static int GetCelsius(double current)
            => (int)(current - 273.15);
        private static int GetFahrenheit(double current)
            => (int)(((current - 273.15) * 1.8) + 32);
    }
}
