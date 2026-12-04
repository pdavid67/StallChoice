using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using StallChoice.Data;
namespace StallChoice.Migrations;

[DbContext(typeof(StallChoiceDbContext))]
[Migration("20261202090000_CreateMarketPlanner")]
partial class CreateMarketPlanner
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "8.0.33");
        modelBuilder.Entity("StallChoice.Models.MarketPlan", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            b.Property<string>("Name").IsRequired().HasMaxLength(80).HasColumnType("TEXT");
            b.Property<string>("Offer").IsRequired().HasMaxLength(140).HasColumnType("TEXT");
            b.Property<string>("Market").IsRequired().HasColumnType("TEXT");
            b.Property<string>("Stall").IsRequired().HasColumnType("TEXT");
            b.Property<DateOnly>("MarketDate").HasColumnType("TEXT");
            b.Property<string>("Weather").IsRequired().HasColumnType("TEXT");
            b.Property<string>("Source").IsRequired().HasColumnType("TEXT");
            b.Property<DateTimeOffset>("Issued").HasColumnType("TEXT");
            b.Property<int>("Units").HasColumnType("INTEGER");
            b.Property<int>("PriceCents").HasColumnType("INTEGER");
            b.Property<int>("CostCents").HasColumnType("INTEGER");
            b.Property<string>("Notes").IsRequired().HasMaxLength(1000).HasColumnType("TEXT");
            b.Property<int>("Revision").IsConcurrencyToken().HasColumnType("INTEGER");
            b.HasKey("Id");
            b.HasIndex("MarketDate");
            b.ToTable("MarketPlans");
        });
        modelBuilder.Entity("StallChoice.Models.VendorOffer", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            b.Property<string>("Rule").IsRequired().HasColumnType("TEXT");
            b.Property<string>("Stall").IsRequired().HasColumnType("TEXT");
            b.Property<string>("Title").IsRequired().HasColumnType("TEXT");
            b.HasKey("Id");
            b.HasIndex("Rule", "Stall").IsUnique();
            b.ToTable("VendorOffers");
            b.HasData(
            new { Id = 1, Rule = "storm", Stall = "Coffee cart", Title = "Indoor pickup coffee boxes" },
            new { Id = 2, Rule = "storm", Stall = "Bakery stall", Title = "Preordered pastry boxes" },
            new { Id = 3, Rule = "storm", Stall = "Artisan goods", Title = "Indoor collection slots" },
            new { Id = 4, Rule = "wet", Stall = "Coffee cart", Title = "Covered coffee pickup" },
            new { Id = 5, Rule = "wet", Stall = "Bakery stall", Title = "Rainy-day pastry pickup boxes" },
            new { Id = 6, Rule = "wet", Stall = "Artisan goods", Title = "Wrapped gifts for covered pickup" },
            new { Id = 7, Rule = "windy", Stall = "Coffee cart", Title = "Prepaid coffee collection" },
            new { Id = 8, Rule = "windy", Stall = "Bakery stall", Title = "Pack-and-go pastry bags" },
            new { Id = 9, Rule = "windy", Stall = "Artisan goods", Title = "Boxed gifts for quick collection" },
            new { Id = 10, Rule = "warm", Stall = "Coffee cart", Title = "Cold brew over ice" },
            new { Id = 11, Rule = "warm", Stall = "Bakery stall", Title = "Citrus cookie packs" },
            new { Id = 12, Rule = "warm", Stall = "Artisan goods", Title = "Washable cotton sun hats" },
            new { Id = 13, Rule = "cool", Stall = "Coffee cart", Title = "Hot cider and coffee" },
            new { Id = 14, Rule = "cool", Stall = "Bakery stall", Title = "Warm cinnamon rolls" },
            new { Id = 15, Rule = "cool", Stall = "Artisan goods", Title = "Hand-knit ear warmers" },
            new { Id = 16, Rule = "mild", Stall = "Coffee cart", Title = "Coffee tasting flights" },
            new { Id = 17, Rule = "mild", Stall = "Bakery stall", Title = "Mix-and-match pastry bags" },
            new { Id = 18, Rule = "mild", Stall = "Artisan goods", Title = "Build-your-own charm sets" });
        });
    }
}
