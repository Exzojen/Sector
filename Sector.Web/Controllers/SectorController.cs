using Microsoft.AspNetCore.Mvc;

namespace Sector.Web.Controllers;

public sealed class SectorController : Controller
{
    [HttpGet]
    public IActionResult Index() => View();
}
