using StallChoice.Models;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;

namespace StallChoice.Services;

public sealed class NOAAWeatherService : INOAAWeatherService
{
    private readonly IHttpClientFactory clients;
    private readonly IMemoryCache cache;
    private readonly ILogger<NOAAWeatherService> logger;
    private readonly Dictionary<string, Outlook> archives;

    private readonly Dictionary<string, Outlook> saved;
    private readonly string cacheDirectory;
    private readonly object snapshotLock = new();
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public NOAAWeatherService(IHttpClientFactory clients, IMemoryCache cache, IWebHostEnvironment env, ILogger<NOAAWeatherService> logger)
    {
        this.clients = clients;
        this.cache = cache;
        this.logger = logger;
        var json = File.ReadAllText(Path.Combine(env.ContentRootPath, "Data", "archive.json"));
        archives = JsonSerializer.Deserialize<Dictionary<string, Outlook>>(json, Json)!;
        saved = JsonSerializer.Deserialize<Dictionary<string, Outlook>>(
            File.ReadAllText(Path.Combine(env.ContentRootPath, "Data", "saved-forecasts.json")), Json)!;
        cacheDirectory = Path.Combine(env.ContentRootPath, "App_Data");
        foreach (var market in Markets.All)
        {
            var path = SnapshotPath(market.Id);
            if (!File.Exists(path)) continue;
            try
            {
                var last = JsonSerializer.Deserialize<Outlook>(File.ReadAllText(path), Json);
                if (last?.Days is { Count: > 0 } && last.Issued > saved[market.Id].Issued)
                    saved[market.Id] = last;
            }
            catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
            {
                logger.LogWarning("Could not load saved forecast for {Market}: {Reason}", market.Id, ex.Message);
            }
        }
    }

    public async Task<(Outlook Forecast, bool LiveUnavailable)> GetAsync(Market market, bool archiveOnly, CancellationToken token)
    {
        if (archiveOnly) return (archives[market.Id], false);
        if (cache.TryGetValue<Outlook>(market.Id, out var recent) && recent is not null) return (recent, false);

        var client = clients.CreateClient("noaa");
        foreach (var fetch in new Func<HttpClient, Market, CancellationToken, Task<Outlook>>[] { LoadGridAsync, DigitalForecast.LoadAsync })
        {
            try
            {
                var outlook = await fetch(client, market, token);
                Remember(market.Id, outlook);
                cache.Set(market.Id, outlook, TimeSpan.FromMinutes(15));
                return (outlook, false);
            }
            catch (Exception ex) when (!token.IsCancellationRequested && ex is HttpRequestException or TaskCanceledException or
                JsonException or System.Xml.XmlException or KeyNotFoundException or InvalidOperationException or FormatException or InvalidDataException)
            {
                logger.LogWarning("NOAA request {Feed} failed for {Market}: {Reason}", fetch.Method.Name, market.Id, ex.Message);
            }
        }

        var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTimeOffset.UtcNow, "America/New_York").DateTime);
        lock (snapshotLock)
        {
            var last = saved[market.Id];
            return (last with { Source = "Saved NOAA forecast", Days = last.Days.Where(d => d.Date >= today).ToList() }, true);
        }
    }

    private string SnapshotPath(string id) => Path.Combine(cacheDirectory, $"forecast-{id}.json");

    private void Remember(string id, Outlook outlook)
    {
        lock (snapshotLock)
        {
            if (outlook.Issued <= saved[id].Issued) return;
            saved[id] = outlook;
            var path = SnapshotPath(id);
            try
            {
                File.WriteAllText(path + ".tmp", JsonSerializer.Serialize(outlook, Json));
                File.Move(path + ".tmp", path, overwrite: true);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                logger.LogWarning("Could not persist forecast for {Market}: {Reason}", id, ex.Message);
            }
        }
    }

    private static async Task<Outlook> LoadGridAsync(HttpClient client, Market market, CancellationToken token)
    {
        using var point = await Load(client, $"https://api.weather.gov/points/{market.Coordinates}", token);
        var url = point.RootElement.GetProperty("properties").GetProperty("forecast").GetString();
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme != "https" || uri.Host != "api.weather.gov")
            throw new InvalidDataException("Forecast URL missing or invalid.");

        using var grid = await Load(client, uri.AbsoluteUri, token);
        var properties = grid.RootElement.GetProperty("properties");
        var updated = properties.GetProperty("updateTime").GetDateTimeOffset();
        var days = new List<MarketDay>();
        foreach (var period in properties.GetProperty("periods").EnumerateArray())
        {
            if (!period.GetProperty("isDaytime").GetBoolean() || period.GetProperty("endTime").GetDateTimeOffset() <= DateTimeOffset.UtcNow) continue;
            var start = period.GetProperty("startTime").GetDateTimeOffset();
            var temp = period.GetProperty("temperature").GetDouble();
            var unit = period.GetProperty("temperatureUnit").GetString();
            if (unit == "C") temp = temp * 9 / 5 + 32;
            else if (unit != "F") throw new InvalidDataException("Unknown temperature unit.");
            int? chance = null;
            if (period.TryGetProperty("probabilityOfPrecipitation", out var pop) && pop.ValueKind == JsonValueKind.Object &&
                pop.TryGetProperty("value", out var value) && value.ValueKind == JsonValueKind.Number)
                chance = (int)Math.Round(value.GetDouble());
            var wind = period.TryGetProperty("windSpeed", out var speed) ? speed.GetString() : null;
            var condition = period.GetProperty("shortForecast").GetString() ?? "Conditions unreported";
            days.Add(new(DateOnly.FromDateTime(start.DateTime), (int)Math.Round(temp), chance, wind, condition));
        }
        if (days.Count == 0) throw new InvalidDataException("No daytime periods in response.");
        return new Outlook("Live NOAA", updated, market.Page, days);
    }

    private static async Task<JsonDocument> Load(HttpClient client, string url, CancellationToken token)
    {
        using var response = await client.GetAsync(url, token);
        response.EnsureSuccessStatusCode();
        using var stream = await response.Content.ReadAsStreamAsync(token);
        return await JsonDocument.ParseAsync(stream, cancellationToken: token);
    }
}
