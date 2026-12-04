using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using StallChoice.Data;
using StallChoice.Models;

namespace StallChoice.Services;

public sealed class MarketRecommendationService(StallChoiceDbContext db) : IMarketRecommendationService
{
    public async Task<(string Offer, string Reason)> RecommendAsync(MarketDay day, string stall, CancellationToken token)
    {
        var (rule, reason) = ChooseRule(day);
        var offer = await db.VendorOffers.AsNoTracking()
            .Where(o => o.Rule == rule && o.Stall == stall).Select(o => o.Title).SingleAsync(token);
        return (offer, reason);
    }

    private static (string Rule, string Reason) ChooseRule(MarketDay day)
    {
        if (Regex.IsMatch(day.Conditions, "thunder|tornado|blizzard|freezing rain|ice storm", RegexOptions.IgnoreCase))
            return ("storm", "Disruptive weather appears in the outlook. Offer indoor pickup and let customers reserve ahead.");
        if (day.Precipitation >= 50)
            return ("wet", $"With a {day.Precipitation}% precipitation chance, take advance orders and arrange a covered handoff.");
        if (day.Wind?.Contains("mph", StringComparison.OrdinalIgnoreCase) == true &&
            Regex.Matches(day.Wind, @"\d+").Any(m => int.TryParse(m.Value, out var speed) && speed >= 20))
            return ("windy", "Forecast wind reaches 20 mph or more. Pack orders ahead for quick collection.");
        if (day.HighF >= 75)
            return ("warm", $"The forecast high is {day.HighF}°F. Feature a product suited to a warm afternoon outdoors.");
        if (day.HighF <= 55)
            return ("cool", $"The forecast high is {day.HighF}°F. Offer customers something warming at the stall.");
        return ("mild", $"The forecast high is {day.HighF}°F. Offer a small assortment for customers browsing the market.");
    }
}
