using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Sector.Lib;
using Sector.Web.Models;

namespace Sector.Web.Controllers;

public sealed class SectorController : Controller
{
    [HttpGet]
    public IActionResult Index() => View(new SectorForm { Radius = "6", Angle = "60" });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(IFormCollection form)
    {
        var model = new SectorForm
        {
            Radius = form[nameof(SectorForm.Radius)].ToString(),
            Angle = form[nameof(SectorForm.Angle)].ToString()
        };

        if (!TryRead(model.Radius, out double radius) || radius <= 0)
            ModelState.AddModelError(nameof(SectorForm.Radius), "Введите радиус больше нуля.");

        if (!TryRead(model.Angle, out double angle) || angle < 0 || angle > 360)
            ModelState.AddModelError(nameof(SectorForm.Angle), "Введите угол от 0 до 360°.");
        else
            model.DiagramAngle = angle;

        if (!ModelState.IsValid)
            return View(model);

        try
        {
            model.Area = CircleSector.Area(radius, angle);
        }
        catch (OverflowException)
        {
            ModelState.AddModelError(string.Empty, "Площадь слишком велика для вычисления.");
        }

        return View(model);
    }

    private static bool TryRead(string input, out double value) =>
        double.TryParse(input.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out value)
        && double.IsFinite(value);
}
