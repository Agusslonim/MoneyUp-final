using Microsoft.AspNetCore.Mvc;
using MoneyUp.Services;
namespace MoneyUp.Controllers;
public class DiagnosticoController : Controller
{
    private readonly DiagnosticoService servicio;
    private readonly IWebHostEnvironment entorno;

    public DiagnosticoController(DiagnosticoService servicio, IWebHostEnvironment entorno)
    {
        this.servicio = servicio;
        this.entorno = entorno;
    }

    [HttpGet("/Diagnostico/BaseDeDatos")]
    public async Task<IActionResult> BaseDeDatos()
    {
        if (!entorno.IsDevelopment())
        {
            return NotFound();
        }
        bool conectado = await servicio.VerificarAsync();
        if (conectado)
        {
            return Ok(new { ok = true, mensaje = "Conexión correcta." });
        }
        return StatusCode(500, new { ok = false, mensaje = "No se pudo validar la base de datos." });
    }
}
