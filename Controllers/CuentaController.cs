using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using MoneyUp.Models;
using MoneyUp.Services;
namespace MoneyUp.Controllers;

public class CuentaController : Controller
{
    private readonly CuentaService servicio;

    public CuentaController(CuentaService servicio)
    {
        this.servicio = servicio;
    }

    [HttpGet]
    public IActionResult Registro()
    {
        if (User.Identity != null && User.Identity.IsAuthenticated)
        {
            return RedirectToAction("Index", "Inicio");
        }
        ViewBag.Title = "Registrarse";
        return View();
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Registro(CuentaRegistroViewModel formulario)
    {
        await servicio.RegistrarAsync(formulario);
        return Ok(new { ok = true, mensaje = "Tu cuenta fue creada. Ya podés iniciar sesión.", navigateUrl = Url.Action("IniciarSesion") });
    }
    [HttpGet]
    public IActionResult IniciarSesion(string? returnUrl = null)
    {
        if (User.Identity != null && User.Identity.IsAuthenticated)
        {
            return RedirectToAction("Index", "Inicio");
        }
        ViewBag.Title = "Inicio de sesión";
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> IniciarSesion(CuentaLoginViewModel formulario, string? returnUrl = null)
    {
        var usuario = await servicio.AutenticarAsync(formulario);
        var identidad = new ClaimsIdentity(new[] {
            new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()), new Claim(ClaimTypes.Name, usuario.NombreCompleto)
        }, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identidad),
            new AuthenticationProperties { IsPersistent = false, ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(60) });
        string? destino = Url.Action("Index", "Inicio");
        if (Url.IsLocalUrl(returnUrl))
        {
            destino = returnUrl;
        }
        return Ok(new { ok = true, navigateUrl = destino });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CerrarSesion()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok(new { ok = true, navigateUrl = Url.Action("IniciarSesion") });
    }
}
