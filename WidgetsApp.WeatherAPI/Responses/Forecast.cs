using System.Text.Json.Serialization;

public record ForecastResponse(
        [property: JsonPropertyName("list")] List<ForecastItem> List
        );

public record ForecastItem(
[property: JsonPropertyName("main")] MainInfo MainF,
    [property: JsonPropertyName("weather")] List<WeatherInfo> Weather,
    [property: JsonPropertyName("dt_txt")] string Dt_txt
);

public record MainInfo(
    [property: JsonPropertyName("temp")] double Temp,
    [property: JsonPropertyName("pressure")] int Pressure
    );

public record WeatherInfo(
    [property: JsonPropertyName("main")] string MainW,
    [property: JsonPropertyName("icon")] string Icon
);