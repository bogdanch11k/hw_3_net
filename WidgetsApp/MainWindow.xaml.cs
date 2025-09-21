using Microsoft.Extensions.Configuration;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using WidgetsApp.WeatherAPI;

namespace WidgetsApp;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly IWeatherAPIService _weatherApiService;
    
    public MainWindow()
    {
        var config = new ConfigurationBuilder()
            .AddJsonFile("config.json")
            .Build();

        _weatherApiService = new WeatherAPIService(config);
        
        InitializeComponent();
    }

    private async void FrameworkElement_OnLoaded(object sender, RoutedEventArgs e)
    {
        var weather = await _weatherApiService.GetCurrentWeatherAsync("Ukraine");

        weatherNameTb.Text = weather.Weather[0].Description;
        tempTb.Text = weather.Main.Temp + " °C";
        weatherImg.Source = new BitmapImage(
            new Uri($"https://openweathermap.org/img/wn/{weather.Weather[0].Icon}@4x.png"));

        var forecastList = await _weatherApiService.GetForecastAsync("Ukraine");

        var days = forecastList.List
            .Where(f => f.Dt_txt.Contains("12:00:00"))
            .Take(3)
            .ToList();

        SetDayWeather(weatherDay1, days[0]);
        SetDayWeather(weatherDay2, days[1]);
        SetDayWeather(weatherDay3, days[2]);
    }

    private void SetDayWeather(StackPanel panel, ForecastItem forecast)
    {
        panel.Children.Clear();

        panel.Children.Add(new TextBlock { Text = forecast.Dt_txt.Split(' ')[0] });
        panel.Children.Add(new TextBlock { Text = $"{forecast.MainF.Temp} °C" });
        panel.Children.Add(new TextBlock { Text = $"Pressure: {forecast.MainF.Pressure} hPa" });
        panel.Children.Add(new TextBlock { Text = forecast.Weather[0].MainW });
        panel.Children.Add(new Image
        {
            Source = new BitmapImage(
                new Uri($"https://openweathermap.org/img/wn/{forecast.Weather[0].Icon}@2x.png")),
            Height = 50
        });
    }

}