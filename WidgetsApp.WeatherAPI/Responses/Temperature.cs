using System.Text.Json.Serialization;

namespace WidgetsApp.WeatherAPI.Responses;

public record Temperature(
    [property: JsonPropertyName("temp")] double Temp,
    [property: JsonPropertyName("pressure")] int Pressure
);