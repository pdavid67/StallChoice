using Microsoft.EntityFrameworkCore;
using StallChoice.Models;

namespace StallChoice.Data;

public class StallChoiceDbContext(DbContextOptions<StallChoiceDbContext> options) : DbContext(options)
{
    public DbSet<MarketPlan> MarketPlans => Set<MarketPlan>();
    public DbSet<VendorOffer> VendorOffers => Set<VendorOffer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MarketPlan>().HasIndex(p => p.MarketDate);
        modelBuilder.Entity<VendorOffer>().HasIndex(o => new { o.Rule, o.Stall }).IsUnique();
        modelBuilder.Entity<VendorOffer>().HasData(
            new VendorOffer { Id = 1, Rule = "storm", Stall = "Coffee cart", Title = "Indoor pickup coffee boxes" },
            new VendorOffer { Id = 2, Rule = "storm", Stall = "Bakery stall", Title = "Preordered pastry boxes" },
            new VendorOffer { Id = 3, Rule = "storm", Stall = "Artisan goods", Title = "Indoor collection slots" },
            new VendorOffer { Id = 4, Rule = "wet", Stall = "Coffee cart", Title = "Covered coffee pickup" },
            new VendorOffer { Id = 5, Rule = "wet", Stall = "Bakery stall", Title = "Rainy-day pastry pickup boxes" },
            new VendorOffer { Id = 6, Rule = "wet", Stall = "Artisan goods", Title = "Wrapped gifts for covered pickup" },
            new VendorOffer { Id = 7, Rule = "windy", Stall = "Coffee cart", Title = "Prepaid coffee collection" },
            new VendorOffer { Id = 8, Rule = "windy", Stall = "Bakery stall", Title = "Pack-and-go pastry bags" },
            new VendorOffer { Id = 9, Rule = "windy", Stall = "Artisan goods", Title = "Boxed gifts for quick collection" },
            new VendorOffer { Id = 10, Rule = "warm", Stall = "Coffee cart", Title = "Cold brew over ice" },
            new VendorOffer { Id = 11, Rule = "warm", Stall = "Bakery stall", Title = "Citrus cookie packs" },
            new VendorOffer { Id = 12, Rule = "warm", Stall = "Artisan goods", Title = "Washable cotton sun hats" },
            new VendorOffer { Id = 13, Rule = "cool", Stall = "Coffee cart", Title = "Hot cider and coffee" },
            new VendorOffer { Id = 14, Rule = "cool", Stall = "Bakery stall", Title = "Warm cinnamon rolls" },
            new VendorOffer { Id = 15, Rule = "cool", Stall = "Artisan goods", Title = "Hand-knit ear warmers" },
            new VendorOffer { Id = 16, Rule = "mild", Stall = "Coffee cart", Title = "Coffee tasting flights" },
            new VendorOffer { Id = 17, Rule = "mild", Stall = "Bakery stall", Title = "Mix-and-match pastry bags" },
            new VendorOffer { Id = 18, Rule = "mild", Stall = "Artisan goods", Title = "Build-your-own charm sets" });
    }
}
