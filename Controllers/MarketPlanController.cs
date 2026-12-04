using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StallChoice.Data;
using StallChoice.Models;
using StallChoice.Services;

namespace StallChoice.Controllers;

public class MarketPlanController(StallChoiceDbContext db, ForecastTicket tickets) : Controller
{
    public async Task<IActionResult> Index(string? search, string? stall, CancellationToken token)
    {
        var plans = db.MarketPlans.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(stall)) plans = plans.Where(p => p.Stall == stall);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            var isDate = DateOnly.TryParseExact(term, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var date);
            plans = plans.Where(p => p.Name.ToLower().Contains(term) || p.Market.ToLower().Contains(term) ||
                p.Stall.ToLower().Contains(term) || p.Offer.ToLower().Contains(term) || p.Notes.ToLower().Contains(term) ||
                (isDate && p.MarketDate == date));
        }
        return View(new PlanListViewModel(await plans.OrderByDescending(p => p.MarketDate)
            .ThenByDescending(p => p.Id).ToListAsync(token), search, stall));
    }

    public async Task<IActionResult> Details(int id)
    {
        var plan = await db.MarketPlans.AsNoTracking().SingleOrDefaultAsync(p => p.Id == id);
        return plan is null ? NotFound() : View(plan);
    }

    [HttpGet]
    public IActionResult Create(string? ticket)
    {
        var origin = tickets.Read(ticket);
        if (origin is null) return ChooseForecast();
        return View(new PlanForm { Ticket = ticket, Origin = origin, Offer = origin.SuggestedOffer });
    }

    [HttpPost]
    public async Task<IActionResult> Create(PlanForm form)
    {
        var origin = tickets.Read(form.Ticket);
        if (origin is null) return ChooseForecast();
        form.Origin = origin;
        if (!ModelState.IsValid) return View(form);
        var plan = new MarketPlan { Market = origin.Market, Stall = origin.Stall, MarketDate = origin.Date,
            Weather = origin.Weather, Source = origin.Source, Issued = origin.Issued };
        form.ApplyTo(plan);
        db.MarketPlans.Add(plan);
        await db.SaveChangesAsync();
        TempData["Message"] = "Market plan saved.";
        return RedirectToAction(nameof(Details), new { plan.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var plan = await db.MarketPlans.FindAsync(id);
        return plan is null ? NotFound() : View(PlanForm.From(plan));
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, PlanForm form)
    {
        var plan = await db.MarketPlans.FindAsync(id);
        if (plan is null) return NotFound();
        form.Origin = PlanOrigin.From(plan);
        if (!ModelState.IsValid) return View(form);
        db.Entry(plan).Property(p => p.Revision).OriginalValue = form.Revision;
        form.ApplyTo(plan);
        plan.Revision++;
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return Changed(); }
        TempData["Message"] = "Changes saved.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var plan = await db.MarketPlans.FindAsync(id);
        return plan is null ? NotFound() : View(plan);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id, int revision)
    {
        var plan = await db.MarketPlans.FindAsync(id);
        if (plan is null) return NotFound();
        db.Entry(plan).Property(p => p.Revision).OriginalValue = revision;
        db.Remove(plan);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return Changed(); }
        TempData["Message"] = "Market plan deleted.";
        return RedirectToAction(nameof(Index));
    }

    private IActionResult Changed()
    {
        TempData["Message"] = "This plan changed in another window. Open it again to review the latest version.";
        return RedirectToAction(nameof(Index));
    }

    private IActionResult ChooseForecast()
    {
        TempData["Message"] = "Choose a forecast and stall type to start your market plan.";
        return RedirectToAction("Index", "Recommendation");
    }
}
