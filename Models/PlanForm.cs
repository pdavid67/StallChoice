using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace StallChoice.Models;

public sealed class PlanForm : IValidatableObject
{
    [Required, StringLength(80), Display(Name = "Plan name")]
    public string Name { get; set; } = "";
    [Required, StringLength(140), Display(Name = "Featured offer")]
    public string Offer { get; set; } = "";
    [Required, Range(1, 10000), Display(Name = "Expected units")]
    public int? Units { get; set; }
    [Required, Range(typeof(decimal), "0", "10000"), Display(Name = "Price per unit ($)")]
    public decimal? Price { get; set; }
    [Required, Range(typeof(decimal), "0", "10000"), Display(Name = "Cost per unit ($)")]
    public decimal? Cost { get; set; }
    [StringLength(1000)] public string? Notes { get; set; }
    public int Revision { get; set; }
    public string? Ticket { get; set; }
    [BindNever] public PlanOrigin? Origin { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (Price.HasValue && decimal.Round(Price.Value, 2) != Price)
            yield return new("Enter a price in dollars and cents.", [nameof(Price)]);
        if (Cost.HasValue && decimal.Round(Cost.Value, 2) != Cost)
            yield return new("Enter a cost in dollars and cents.", [nameof(Cost)]);
    }

    public static PlanForm From(MarketPlan plan) => new()
    {
        Name = plan.Name, Offer = plan.Offer, Units = plan.Units, Price = plan.PriceCents / 100m,
        Cost = plan.CostCents / 100m, Notes = plan.Notes, Revision = plan.Revision, Origin = PlanOrigin.From(plan)
    };

    public void ApplyTo(MarketPlan plan)
    {
        plan.Name = Name.Trim();
        plan.Offer = Offer.Trim();
        plan.Units = Units!.Value;
        plan.PriceCents = decimal.ToInt32(Price!.Value * 100);
        plan.CostCents = decimal.ToInt32(Cost!.Value * 100);
        plan.Notes = Notes?.Trim() ?? "";
    }
}

public record PlanOrigin(string Market, string Stall, DateOnly Date, string Weather, string Source,
    DateTimeOffset Issued, string SuggestedOffer)
{
    public static PlanOrigin From(MarketPlan plan) => new(plan.Market, plan.Stall, plan.MarketDate,
        plan.Weather, plan.Source, plan.Issued, plan.Offer);
}
