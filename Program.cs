// WeatherApp - ASP.NET Core Minimal API
// Dipendenze NuGet: Microsoft.AspNetCore.OpenApi (già incluso in .NET 8 WebAPI template)
//
// Come avviare:
//   dotnet run
// Il server gira su http://localhost:5000
// Il file wwwroot/index.html viene servito automaticamente.

using System.Net.Http;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient("weather", client =>
{
    client.DefaultRequestHeaders.Add("User-Agent", "WeatherApp");
});

// Serve i file statici da wwwroot/ (index.html, css, js...)
builder.Services.AddSpaStaticFiles(config => config.RootPath = "wwwroot");

var app = builder.Build();

app.UseStaticFiles();

// ---------------------------------------------------------------------------
// GET /api/weather?city=Torino
// Restituisce JSON con dati attuali e previsioni 7 giorni + 24h orarie.
// ---------------------------------------------------------------------------
app.MapGet("/api/weather", async (string city, IHttpClientFactory factory) =>
{
    if (string.IsNullOrWhiteSpace(city))
        return Results.BadRequest(new { error = "Parametro 'city' mancante o vuoto." });

    using var client = factory.CreateClient("weather");

    // 1. Geocoding
    string geoUrl = $"https://geocoding-api.open-meteo.com/v1/search?name={Uri.EscapeDataString(city)}&count=1&language=it";

    HttpResponseMessage geoResponse;
    try { geoResponse = await client.GetAsync(geoUrl); }
    catch (Exception ex) { return Results.Problem($"Errore di rete (geocoding): {ex.Message}"); }

    if (!geoResponse.IsSuccessStatusCode)
        return Results.Problem($"Errore API geocoding: {geoResponse.StatusCode}");

    string geoContent = await geoResponse.Content.ReadAsStringAsync();
    using JsonDocument geoJson = JsonDocument.Parse(geoContent);

    if (!geoJson.RootElement.TryGetProperty("results", out JsonElement results) ||
        results.GetArrayLength() == 0)
        return Results.NotFound(new { error = "Città non trovata." });

    double lat  = results[0].GetProperty("latitude").GetDouble();
    double lon  = results[0].GetProperty("longitude").GetDouble();
    string name    = results[0].GetProperty("name").GetString() ?? city;
    string country = results[0].TryGetProperty("country", out var c) ? c.GetString() ?? "" : "";

    // 2. Forecast
    string forecastUrl =
        $"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}" +
        $"&daily=temperature_2m_max,temperature_2m_min,precipitation_sum,weathercode" +
        $"&hourly=temperature_2m,precipitation_probability,weathercode" +
        $"&current_weather=true" +
        $"&current=relative_humidity_2m,precipitation" +
        $"&windspeed_unit=kmh&timezone=auto";

    HttpResponseMessage forecastResponse;
    try { forecastResponse = await client.GetAsync(forecastUrl); }
    catch (Exception ex) { return Results.Problem($"Errore di rete (forecast): {ex.Message}"); }

    if (!forecastResponse.IsSuccessStatusCode)
        return Results.Problem($"Errore API meteo: {forecastResponse.StatusCode}");

    string forecastContent = await forecastResponse.Content.ReadAsStringAsync();
    using JsonDocument forecastJson = JsonDocument.Parse(forecastContent);

    var root = forecastJson.RootElement;

    // Dati attuali
    var cw          = root.GetProperty("current_weather");
    double temp     = cw.GetProperty("temperature").GetDouble();
    double windspeed = cw.GetProperty("windspeed").GetDouble();
    int weathercode = cw.GetProperty("weathercode").GetInt32();

    var cur         = root.TryGetProperty("current", out var curEl) ? curEl : (JsonElement?)null;
    double humidity    = cur?.TryGetProperty("relative_humidity_2m", out var humEl) == true ? humEl.GetDouble() : 0;
    double precipitation = cur?.TryGetProperty("precipitation", out var precEl) == true ? precEl.GetDouble() : 0;

    // Daily
    var daily        = root.GetProperty("daily");
    var dates        = daily.GetProperty("time").EnumerateArray().Select(e => e.GetString()).ToList();
    var maxTemps     = daily.GetProperty("temperature_2m_max").EnumerateArray().Select(e => e.GetDouble()).ToList();
    var minTemps     = daily.GetProperty("temperature_2m_min").EnumerateArray().Select(e => e.GetDouble()).ToList();
    var precipSum    = daily.GetProperty("precipitation_sum").EnumerateArray().Select(e => e.GetDouble()).ToList();
    var dailyCodes   = daily.GetProperty("weathercode").EnumerateArray().Select(e => e.GetInt32()).ToList();

    // Hourly
    var hourly       = root.GetProperty("hourly");
    var hTimes       = hourly.GetProperty("time").EnumerateArray().Select(e => e.GetString()).ToList();
    var hTemps       = hourly.GetProperty("temperature_2m").EnumerateArray().Select(e => e.GetDouble()).ToList();
    var hRain        = hourly.GetProperty("precipitation_probability").EnumerateArray().Select(e => e.GetInt32()).ToList();
    var hCodes       = hourly.GetProperty("weathercode").EnumerateArray().Select(e => e.GetInt32()).ToList();

    // Costruisco la risposta come oggetto anonimo (serializzato in JSON da ASP.NET)
    var response = new
    {
        city    = name,
        country,
        latitude  = lat,
        longitude = lon,
        timezone  = root.TryGetProperty("timezone", out var tz) ? tz.GetString() : "auto",
        current = new
        {
            temperature  = temp,
            windspeed,
            humidity,
            precipitation,
            weathercode,
        },
        hourly = hTimes.Take(24).Select((t, i) => new
        {
            time  = t,
            temperature = hTemps[i],
            precipitation_probability = hRain[i],
            weathercode = hCodes[i]
        }),
        daily = dates.Take(7).Select((d, i) => new
        {
            date        = d,
            temp_max    = maxTemps[i],
            temp_min    = minTemps[i],
            precipitation = precipSum[i],
            weathercode = dailyCodes[i]
        })
    };

    return Results.Ok(response);
});

// Fallback: tutte le route non-API servono index.html (utile per SPA)
app.MapFallbackToFile("index.html");

app.Run();
