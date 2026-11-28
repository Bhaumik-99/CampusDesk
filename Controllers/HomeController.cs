using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace CampusDesk.Controllers;

public sealed class HomeController : Controller
{
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(Activity.Current?.Id ?? HttpContext.TraceIdentifier);
    }
}
