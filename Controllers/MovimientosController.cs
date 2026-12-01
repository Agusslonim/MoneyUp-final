using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoneyUp.Infrastructure;
using MoneyUp.Models;
using MoneyUp.Services;
namespace MoneyUp.Controllers;

[Authorize]
public class MovimientosController : Controller
{
    private readonly MovimientoService servicio;
    private readonly UsuarioActual usuario;

    public MovimientosController(MovimientoService servicio, UsuarioActual usuario)
    {
        this.servicio = servicio;
        this.usuario = usuario;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int? mes, int? anio, string? busqueda, int? categoria, int pagina = 1)
    {
        ViewBag.Pagina = await servicio.ObtenerAsync(usuario.Id, mes, anio, busqueda, categoria, pagina);
        ViewBag.Hoy = DateTime.Today.ToString("yyyy-MM-dd");
        ViewBag.CategoriasIngreso = servicio.CategoriasIngreso(ViewBag.Pagina);
        ViewBag.CategoriasGasto = servicio.CategoriasGasto(ViewBag.Pagina);
        if (Request.Headers["X-MoneyUp-Fragment"] == "1")
        {
            return PartialView("_Contenido");
        }
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistrarIngreso(RegistrarIngresoFormViewModel formulario)
    {
        await servicio.RegistrarAsync(usuario.Id, formulario, true);
        return Ok(new { ok = true, mensaje = "Ingreso registrado correctamente", refreshUrl = Url.Action(nameof(Index), new { mes = formulario.FechaMovimiento?.Month, anio = formulario.FechaMovimiento?.Year }) });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistrarGasto(RegistrarIngresoFormViewModel formulario)
    {
        await servicio.RegistrarAsync(usuario.Id, formulario, false);
        return Ok(new { ok = true, mensaje = "Gasto registrado correctamente", refreshUrl = Url.Action(nameof(Index), new { mes = formulario.FechaMovimiento?.Month, anio = formulario.FechaMovimiento?.Year }) });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(int idMovimiento, string? origen)
    {
        await servicio.EliminarAsync(usuario.Id, idMovimiento, origen);
        return Ok(new { ok = true, mensaje = "Movimiento eliminado correctamente" });
    }
}
