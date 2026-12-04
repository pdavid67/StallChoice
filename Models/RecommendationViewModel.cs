using System.ComponentModel.DataAnnotations;

namespace StallChoice.Models;

public class MarketSelection
{
    [Required, Display(Name = "Market location")] public string MarketId { get; set; } = "morgantown";
    [Required, Display(Name = "Stall type")] public string Stall { get; set; } = "Bakery stall";
    public bool Archive { get; set; }
    public DateOnly? Day { get; set; }
}
public record RecommendationViewModel(Market Market, string Stall, Outlook Forecast, MarketDay Day,
    string Offer, string Reason, bool LiveUnavailable, string Ticket);
public record PlanListViewModel(IReadOnlyList<MarketPlan> Plans, string? Search, string? Stall);
public record ErrorViewModel(string RequestId);
