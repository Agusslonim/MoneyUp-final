using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using MoneyUp.Services;
namespace MoneyUp.Infrastructure;

// Solo responsabilidades HTTP: binding, sesión, errores y metadatos del Layout.
public sealed class PeticionFiltro(ILogger<PeticionFiltro> logger) : IAsyncActionFilter, IExceptionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (context.Controller is Controller controller)
        {
            var seccion = context.RouteData.Values["controller"]?.ToString() ?? "Home";
            controller.ViewBag.Title = seccion;
            controller.ViewBag.Layout = seccion == "Cuenta" ? "_LayoutCuenta" : seccion == "Home" ? "_Layout" : "_LayoutPrivado";
            controller.ViewBag.InicioActivo = seccion == "Inicio" ? "active" : "";
            controller.ViewBag.MovimientosActivo = seccion == "Movimientos" ? "active" : "";
            controller.ViewBag.MetasActivo = seccion == "Metas" ? "active" : "";
        }
        if (context.HttpContext.User.Identity?.IsAuthenticated == true &&
            (!int.TryParse(context.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) || id <= 0))
        {
            context.Result = new UnauthorizedObjectResult(new { ok = false, mensaje = "Volvé a iniciar sesión." });
            return;
        }
        if (!context.ModelState.IsValid)
        {
            var errores = context.ModelState.Where(x => x.Value?.Errors.Count > 0).ToDictionary(x => x.Key,
                x => x.Value!.Errors.Select(e => string.IsNullOrEmpty(e.ErrorMessage) ? "El valor ingresado no es válido." : e.ErrorMessage).ToArray());
            context.Result = new BadRequestObjectResult(new { ok = false, mensaje = "Revisá los datos ingresados.", errores });
            return;
        }
        await next();
    }
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is ValidacionException validacion)
            context.Result = new BadRequestObjectResult(new { ok = false, mensaje = validacion.Message, errores = validacion.Errores });
        else
        {
            logger.LogError(context.Exception, "Error en {Ruta}", context.HttpContext.Request.Path);
            context.Result = new ObjectResult(new { ok = false, mensaje = "No pudimos completar la operación. Intentá nuevamente." }) { StatusCode = 500 };
        }
        context.ExceptionHandled = true;
    }
}
