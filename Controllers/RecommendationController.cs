using Microsoft.AspNetCore.Mvc;
using StallChoice.Models;
using StallChoice.Services;

namespace StallChoice.Controllers;

public class RecommendationController(INOAAWeatherService weather, IMarketRecommendationService offers,
    ForecastTicket tickets) : Controller
{
    public IActionResult Index() => View(new MarketSelection());

    [HttpPost, ActionName("Results")]
    public IActionResult Choose(MarketSelection selection)
    {
        if (!ValidSelection(selection)) return View("Index", selection);
        return RedirectToAction(nameof(Results), new { selection.MarketId, selection.Stall, selection.Archive });
    }

    [HttpGet]
    public async Task<IActionResult> Results(MarketSelection selection, CancellationToken token)
    {
        if (!ValidSelection(selection)) return View("Index", selection);
        var market = Markets.Find(selection.MarketId)!;
        var (forecast, unavailable) = await weather.GetAsync(market, selection.Archive, token);
        if (forecast.Days.Count == 0) return View("Unavailable", selection);
        var selected = forecast.Days.FirstOrDefault(d => d.Date == selection.Day);
        if (selection.Day.HasValue && selected is null)
            ViewData["DateNotice"] = "That date is outside this forecast. Showing the first available day.";
        var day = selected ?? forecast.Days[0];
        var (offer, reason) = await offers.RecommendAsync(day, selection.Stall, token);
        var origin = new PlanOrigin(market.Name, selection.Stall, day.Date, day.Summary, forecast.Source, forecast.Issued, offer);
        return View(new RecommendationViewModel(market, selection.Stall, forecast, day, offer, reason, unavailable, tickets.Issue(origin)));
    }

    private bool ValidSelection(MarketSelection choice)
    {
        if (Markets.Find(choice.MarketId) is null) ModelState.AddModelError(nameof(choice.MarketId), "Choose a listed market.");
        if (!Markets.Stalls.Contains(choice.Stall)) ModelState.AddModelError(nameof(choice.Stall), "Choose a listed stall type.");
        return ModelState.IsValid;
    }
}
