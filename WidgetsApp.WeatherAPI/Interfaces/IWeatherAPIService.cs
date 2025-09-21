using WidgetsApp.WeatherAPI.Responses;

public interface IWeatherAPIService
{
    Task<WeatherData> GetCurrentWeatherAsync(string cityName);
    Task<ForecastData> GetForecastAsync(string cityName);
}