using System.Globalization;

namespace StallChoice.Models;

public record Market(string Id, string Name, string Coordinates, string Page);

public record MarketDay(DateOnly Date, int HighF, int? Precipitation, string? Wind, string Conditions)
{
    public string RainLabel => Precipitation is int chance ? $"{chance}%" : "Unreported";
    public string Summary => $"{HighF}°F · {Conditions} · precipitation: {RainLabel} · wind: {Wind ?? "Unreported"}";
}
public record Outlook(string Source, DateTimeOffset Issued, string SourceUrl, List<MarketDay> Days);

public static class Markets
{
    public static readonly Market[] All =
    [
        new("morgantown", "Morgantown, WV", "39.63,-79.96", "https://forecast.weather.gov/MapClick.php?lat=39.63&lon=-79.96"),
        new("college-park", "College Park, MD", "38.9963,-76.9356", "https://forecast.weather.gov/MapClick.php?lat=38.9963&lon=-76.9356")
    ];
    public static readonly string[] Stalls = ["Coffee cart", "Bakery stall", "Artisan goods"];
    public static Market? Find(string? id) => All.FirstOrDefault(m => m.Id == id);
    public static string IssuedAt(DateTimeOffset time) =>
        TimeZoneInfo.ConvertTime(time, TimeZoneInfo.FindSystemTimeZoneById("America/New_York"))
            .ToString("MMM d, yyyy 'at' h:mm tt", CultureInfo.GetCultureInfo("en-US")) + " ET";
}
