using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StallChoice.Models;

public class MarketPlan
{
    public int Id { get; set; }
    [MaxLength(80)] public string Name { get; set; } = "";
    [MaxLength(140)] public string Offer { get; set; } = "";
    public string Market { get; set; } = "";
    public string Stall { get; set; } = "";
    public DateOnly MarketDate { get; set; }
    public string Weather { get; set; } = "";
    public string Source { get; set; } = "";
    public DateTimeOffset Issued { get; set; }
    public int Units { get; set; }
    public int PriceCents { get; set; }
    public int CostCents { get; set; }
    [MaxLength(1000)] public string Notes { get; set; } = "";
    [ConcurrencyCheck] public int Revision { get; set; } = 1;
    [NotMapped] public decimal GrossProfit => Units * ((PriceCents - CostCents) / 100m);
    [NotMapped] public decimal BatchCost => Units * (CostCents / 100m);
    [NotMapped] public int? UnitsToCoverBatchCost => CostCents == 0 ? 0
        : PriceCents < CostCents ? null
        : (int)decimal.Ceiling((decimal)Units * CostCents / PriceCents);
}

public class VendorOffer
{
    public int Id { get; set; }
    public string Rule { get; set; } = "";
    public string Stall { get; set; } = "";
    public string Title { get; set; } = "";
}
