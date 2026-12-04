using System.Globalization;
using System.Xml.Linq;
using StallChoice.Models;

namespace StallChoice.Services;

internal static class DigitalForecast
{
    public static async Task<Outlook> LoadAsync(HttpClient client, Market market, CancellationToken token)
    {
        var coordinates = market.Coordinates.Split(',');
        var url = "https://digital.weather.gov/xml/sample_products/browser_interface/ndfdBrowserClientByDay.php"
            + $"?lat={coordinates[0]}&lon={coordinates[1]}&format=12+hourly&numDays=7&Unit=e&XMLformat=DWML";
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Accept.ParseAdd("application/xml");
        using var response = await client.SendAsync(request, token);
        response.EnsureSuccessStatusCode();
        using var stream = await response.Content.ReadAsStreamAsync(token);
        var xml = await XDocument.LoadAsync(stream, LoadOptions.None, token);
        var issued = (DateTimeOffset?)xml.Root?.Element("head")?.Element("product")?.Element("creation-date");
        var data = xml.Root?.Element("data");
        var parameters = data?.Element("parameters");
        if (issued is null || data is null || parameters is null)
            throw new InvalidDataException("Incomplete NOAA digital forecast.");

        var highs = parameters.Elements("temperature").FirstOrDefault(x => (string?)x.Attribute("type") == "maximum");
        if ((string?)highs?.Attribute("units") != "Fahrenheit")
            throw new InvalidDataException("Daytime highs in Fahrenheit are unavailable.");

        var rain = DayValues(parameters.Element("probability-of-precipitation"), "value");
        var weather = DayValues(parameters.Element("weather"), "weather-conditions");
        var days = new List<MarketDay>();
        foreach (var (date, high) in DayValues(highs, "value").OrderBy(kv => kv.Key))
        {
            if (!int.TryParse(high.Value, out var temperature)) continue;
            var chance = int.TryParse(rain.GetValueOrDefault(date)?.Value, out var pop) ? (int?)pop : null;
            var summary = (string?)weather.GetValueOrDefault(date)?.Attribute("weather-summary");
            days.Add(new(date, temperature, chance, null, summary ?? "Conditions unreported"));
        }
        if (days.Count == 0) throw new InvalidDataException("No remaining market days.");
        return new Outlook("Live NOAA (NDFD)", issued.Value, url, days);

        Dictionary<DateOnly, XElement> DayValues(XElement? series, string valueName)
        {
            var result = new Dictionary<DateOnly, XElement>();
            if (series is null) return result;
            var key = (string?)series.Attribute("time-layout");
            var layout = data.Elements("time-layout").FirstOrDefault(x => x.Element("layout-key")?.Value == key);
            if (layout is null) return result;
            var starts = layout.Elements("start-valid-time").ToArray();
            var ends = layout.Elements("end-valid-time").ToArray();
            var values = series.Elements(valueName).ToArray();
            for (int i = 0; i < Math.Min(starts.Length, values.Length); ++i)
            {
                var start = DateTimeOffset.Parse(starts[i].Value, CultureInfo.InvariantCulture);
                var end = i < ends.Length ? DateTimeOffset.Parse(ends[i].Value, CultureInfo.InvariantCulture) : start.AddHours(12);
                if (start.Hour is >= 5 and < 18 && end > DateTimeOffset.UtcNow)
                    result[DateOnly.FromDateTime(start.DateTime)] = values[i];
            }
            return result;
        }
    }
}
