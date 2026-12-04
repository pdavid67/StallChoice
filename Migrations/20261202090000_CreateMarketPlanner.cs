using Microsoft.EntityFrameworkCore.Migrations;

namespace StallChoice.Migrations;

public partial class CreateMarketPlanner : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(name: "MarketPlans", columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false).Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                Offer = table.Column<string>(type: "TEXT", maxLength: 140, nullable: false),
                Market = table.Column<string>(type: "TEXT", nullable: false),
                Stall = table.Column<string>(type: "TEXT", nullable: false),
                MarketDate = table.Column<DateOnly>(type: "TEXT", nullable: false),
                Weather = table.Column<string>(type: "TEXT", nullable: false),
                Source = table.Column<string>(type: "TEXT", nullable: false),
                Issued = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                Units = table.Column<int>(type: "INTEGER", nullable: false),
                PriceCents = table.Column<int>(type: "INTEGER", nullable: false),
                CostCents = table.Column<int>(type: "INTEGER", nullable: false),
                Notes = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                Revision = table.Column<int>(type: "INTEGER", nullable: false)
            }, constraints: table => table.PrimaryKey("PK_MarketPlans", x => x.Id));
        migrationBuilder.CreateTable(name: "VendorOffers", columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false).Annotation("Sqlite:Autoincrement", true),
                Rule = table.Column<string>(type: "TEXT", nullable: false),
                Stall = table.Column<string>(type: "TEXT", nullable: false),
                Title = table.Column<string>(type: "TEXT", nullable: false)
            }, constraints: table => table.PrimaryKey("PK_VendorOffers", x => x.Id));
        migrationBuilder.CreateIndex("IX_MarketPlans_MarketDate", "MarketPlans", "MarketDate");
        migrationBuilder.CreateIndex("IX_VendorOffers_Rule_Stall", "VendorOffers", new[] { "Rule", "Stall" }, unique: true);
        migrationBuilder.InsertData("VendorOffers", new[] { "Id", "Rule", "Stall", "Title" }, new object[,]
        {
            { 1, "storm", "Coffee cart", "Indoor pickup coffee boxes" },
            { 2, "storm", "Bakery stall", "Preordered pastry boxes" },
            { 3, "storm", "Artisan goods", "Indoor collection slots" },
            { 4, "wet", "Coffee cart", "Covered coffee pickup" },
            { 5, "wet", "Bakery stall", "Rainy-day pastry pickup boxes" },
            { 6, "wet", "Artisan goods", "Wrapped gifts for covered pickup" },
            { 7, "windy", "Coffee cart", "Prepaid coffee collection" },
            { 8, "windy", "Bakery stall", "Pack-and-go pastry bags" },
            { 9, "windy", "Artisan goods", "Boxed gifts for quick collection" },
            { 10, "warm", "Coffee cart", "Cold brew over ice" },
            { 11, "warm", "Bakery stall", "Citrus cookie packs" },
            { 12, "warm", "Artisan goods", "Washable cotton sun hats" },
            { 13, "cool", "Coffee cart", "Hot cider and coffee" },
            { 14, "cool", "Bakery stall", "Warm cinnamon rolls" },
            { 15, "cool", "Artisan goods", "Hand-knit ear warmers" },
            { 16, "mild", "Coffee cart", "Coffee tasting flights" },
            { 17, "mild", "Bakery stall", "Mix-and-match pastry bags" },
            { 18, "mild", "Artisan goods", "Build-your-own charm sets" }
        });
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("VendorOffers");
        migrationBuilder.DropTable("MarketPlans");
    }
}
