// Point forecast: the forecast at coordinates with an explicit elevation (the top of a lift), with a free API
// key. Make one at https://oureawx.com/account and set OUREA_API_KEY; without one this says so and exits.
using EnsembleWeather;

string? apiKey = Environment.GetEnvironmentVariable("OUREA_API_KEY"); // free API key, 1,000 coordinate forecasts a month
if (string.IsNullOrEmpty(apiKey))
{
    Console.WriteLine("point_forecast: set OUREA_API_KEY to your free API key to run this example.");
    return;
}

using var client = new EnsembleWeatherClient(apiKey);
ForecastResponse forecast = await client.GetPointForecastAsync(45.3311, -121.6649, elevationMeters: 2100,
    new ForecastOptions { MaxHours = 48 });

PointInfo? point = forecast.Point;
Console.WriteLine($"Computed at {point?.Latitude}, {point?.Longitude}, {point?.Elevation} {forecast.UnitLabels.Length} ({point?.ElevationSource})");
foreach (TimeSeriesPoint hour in forecast.Forecast.Timeseries.Take(6))
{
    Quantiles t = hour.Ensemble.Temperature;
    Console.WriteLine($"  {hour.ValidTime:ddd HH:mm}Z  median {t.Median:F1}{forecast.UnitLabels.Temperature}, snow chance {hour.Ensemble.Snowfall?.Probability:P0}");
}
