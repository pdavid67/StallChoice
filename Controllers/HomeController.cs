using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using StallChoice.Models;

namespace StallChoice.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View(new MarketSelection());
    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View(new ErrorViewModel(Activity.Current?.Id ?? HttpContext.TraceIdentifier));
}

