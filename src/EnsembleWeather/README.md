# EnsembleWeather

Official .NET SDK for the [Ourea](https://oureawx.com) probabilistic weather API: ensemble forecasts for the
contiguous United States where every value is a distribution, with server-computed probabilities and storm totals.

```csharp
using EnsembleWeather;

// Free API key (1,000 coordinate forecasts a month): create an account at https://oureawx.com/register,
// then make a key at https://oureawx.com/account.
using var client = new EnsembleWeatherClient(Environment.GetEnvironmentVariable("OUREA_API_KEY"));
ForecastResponse point = await client.GetPointForecastAsync(45.3311, -121.6649, elevationMeters: 2100);
Console.WriteLine($"Median temperature next hour: {point.Forecast.Timeseries[0].Ensemble.Temperature.Median}");
```

Past 1,000 a month a free key gets `429 MONTHLY_QUOTA_EXCEEDED` (a `RateLimitExceededException`) until the month
turns. No key at all: named locations (ski areas, passes, towns) are open to anonymous calls.

```csharp
using var keyless = new EnsembleWeatherClient(); // anonymous unless OUREA_API_KEY is set
var options = new ForecastOptions();
options.Probabilities.Add(ProbabilityTerm.AtLeast(ForecastVariable.Snowfall, Threshold.Inches(6)));

ForecastResponse forecast = await keyless.GetLocationForecastAsync("or/mt-hood-meadows", options);
ProbabilityResult snow = forecast.Probabilities[0];
Console.WriteLine($"P(>= 6 in snow, next 24 h) = {snow.Probability:P0} of {snow.Members} members");
```

- Targets .NET 8+ and .NET Standard 2.0; trimming and Native AOT compatible on .NET 8+.
- Canonical, edge-cacheable requests; an `ETag` cache on by default; retries with backoff; typed errors.
- Dependency injection: [EnsembleWeather.Extensions.DependencyInjection](https://www.nuget.org/packages/EnsembleWeather.Extensions.DependencyInjection).

Documentation: https://docs.oureawx.com/dotnet · Source: https://github.com/Ourea-Technologies/ensemble-weather-dotnet ·
Licence: BSD-2-Clause.
