// Error handling: catch errors by type and code, and read the rate-limit state. Runs with or without
// OUREA_API_KEY (a free API key, 1,000 coordinate forecasts a month).
using EnsembleWeather;

using var client = new EnsembleWeatherClient(); // reads OUREA_API_KEY, if set

// A Pro-only option: per-model breakdowns. A free key or no key gets 403 PRO_REQUIRED; a Pro key gets the forecast.
try
{
    await client.GetLocationForecastAsync("or/mt-hood-meadows", new ForecastOptions { Models = true });
    Console.WriteLine("Models: served (a Pro key).");
}
catch (PermissionDeniedException ex)
{
    Console.WriteLine($"Needs Pro ({ex.ErrorCode}, HTTP {ex.StatusCode}): {ex.ApiMessage}");
}

// A forecast by coordinates. A free key has 1,000 a month; past that the API answers 429 MONTHLY_QUOTA_EXCEEDED
// until 00:00 UTC on the 1st, and RetryAfter says how long that is (the SDK throws at once rather than wait days).
// With no key it is PRO_REQUIRED, which may name a nearby location that needs no key.
try
{
    await client.GetPointForecastAsync(45.33, -121.67);
    Console.WriteLine("Coordinates: served.");
}
catch (RateLimitExceededException ex) when (ex.ErrorCode == "MONTHLY_QUOTA_EXCEEDED")
{
    Console.WriteLine($"Monthly coordinate allowance used up; resets in {ex.RetryAfter?.TotalSeconds} s.");
}
catch (RateLimitExceededException ex)
{
    Console.WriteLine($"Rate limited; retry after {ex.RetryAfter?.TotalSeconds} s.");
}
catch (PermissionDeniedException ex)
{
    Console.WriteLine(ex.NearestLocation is NearestLocation near
        ? $"No key: try {near.Url} ({near.Slug}, {near.DistanceKilometers} km away) without a key."
        : $"No key ({ex.ErrorCode}, HTTP {ex.StatusCode}): {ex.ApiMessage}");
}

// Coordinates outside the forecast domain (CONUS).
try
{
    await client.GetPointForecastAsync(51.5, -0.12); // London: outside the CONUS coverage
}
catch (OutsideCoverageException ex)
{
    Console.WriteLine($"Outside coverage ({ex.ErrorCode}, HTTP {ex.StatusCode}): {ex.ApiMessage}");
}
catch (PermissionDeniedException ex) when (ex.ErrorCode == "PRO_REQUIRED")
{
    Console.WriteLine($"No key: PRO_REQUIRED comes first (HTTP {ex.StatusCode}).");
}
catch (RateLimitExceededException ex)
{
    Console.WriteLine($"Rate limited ({ex.ErrorCode}); retry after {ex.RetryAfter?.TotalSeconds} s.");
}
catch (EnsembleWeatherException ex)
{
    Console.WriteLine($"Ourea API error {ex.ErrorCode} (HTTP {ex.StatusCode}, request {ex.RequestId}): {ex.Message}");
}

ForecastResponse forecast = await client.GetLocationForecastAsync("or/mt-hood-meadows");
if (forecast.Metadata.RateLimit is RateLimitState limit)
{
    Console.WriteLine($"Rate limit: {limit.Remaining} of {limit.Limit} left, whole again in {limit.Reset?.TotalSeconds} s ({limit.Policy})");
}
else
{
    Console.WriteLine("No rate-limit headers: an edge-cacheable (anonymous) response carries none.");
}
