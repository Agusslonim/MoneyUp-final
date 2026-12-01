using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using MoneyUp.Services;
using MoneyUp.Infrastructure;
namespace MoneyUp.Controllers;
[Authorize]
public class InicioController : Controller
{
    private readonly InicioService servicio;
    private readonly UsuarioActual usuario;

    public InicioController(InicioService servicio, UsuarioActual usuario)
    {
        this.servicio = servicio;
        this.usuario = usuario;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        ViewBag.Pagina = await servicio.ObtenerAsync(usuario.Id);
        if (ViewBag.Pagina is null)
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction("IniciarSesion", "Cuenta");
        }
        return View();
    }
}
