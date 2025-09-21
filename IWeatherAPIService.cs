using System.Threading.Tasks;

namespace WidgetsApp.WeatherAPI.Interfaces
{
    public interface IWeatherAPIService
    {
        Task<WeatherData> GetCurrentWeatherAsync(string cityName);
        Task<ForecastData> GetForecastAsync(string cityName);
    }
}