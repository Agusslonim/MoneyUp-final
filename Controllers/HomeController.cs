using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MoneyUp.Services;
namespace MoneyUp.Controllers;
public class HomeController : Controller
{
    private readonly LandingService servicio;

    public HomeController(LandingService servicio)
    {
        this.servicio = servicio;
    }

    public IActionResult Index()
    {
        ViewBag.Pagina = servicio.Obtener();
        return View();
    }
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        ViewBag.RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        return View();
    }
}
