using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using StallChoice.Data;
using StallChoice.Services;

var builder = WebApplication.CreateBuilder(args);
var dataDirectory = Directory.CreateDirectory(Path.Combine(builder.Environment.ContentRootPath, "App_Data"));
builder.Services.AddDataProtection()
    .SetApplicationName("StallChoice")
    .PersistKeysToFileSystem(dataDirectory.CreateSubdirectory("Keys"));
builder.Services.AddControllersWithViews(options =>
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
builder.Services.AddDbContext<StallChoiceDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("MarketDatabase")));
builder.Services.AddMemoryCache();
builder.Services.AddHttpClient("noaa", client =>
{
    client.Timeout = TimeSpan.FromSeconds(6);
    client.DefaultRequestHeaders.UserAgent.ParseAdd("StallChoice-MarketPlanner/2.0");
    client.DefaultRequestHeaders.Accept.ParseAdd("application/geo+json");
});
builder.Services.AddSingleton<INOAAWeatherService, NOAAWeatherService>();
builder.Services.AddScoped<IMarketRecommendationService, MarketRecommendationService>();
builder.Services.AddSingleton<ForecastTicket>();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<StallChoiceDbContext>();
    db.Database.Migrate();
}
if (!app.Environment.IsDevelopment()) app.UseExceptionHandler("/Home/Error");
app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
app.Run();
