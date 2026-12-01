using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoneyUp.Infrastructure;
using MoneyUp.Models;
using MoneyUp.Services;
namespace MoneyUp.Controllers;

[Authorize]
public class MetasController : Controller
{
    private readonly MetaService servicio;
    private readonly UsuarioActual usuario;

    public MetasController(MetaService servicio, UsuarioActual usuario)
    {
        this.servicio = servicio;
        this.usuario = usuario;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? estado)
    {
        ViewBag.Pagina = await servicio.ObtenerAsync(usuario.Id, estado);
        if (Request.Headers["X-MoneyUp-Fragment"] == "1")
        {
            return PartialView("_Contenido");
        }
        return View();
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(CrearMetaFormViewModel formulario)
    {
        var estado = await servicio.CrearAsync(usuario.Id, formulario);
        return Ok(new { ok = true, mensaje = "Meta creada correctamente", refreshUrl = Url.Action("Index", new { estado = estado }) });
    }
}
