using MoneyUp.Data;
using MoneyUp.Models;
namespace MoneyUp.Services;

public sealed class MetaService(MetaDataService datos)
{
    public Task<MetasIndexViewModel> ObtenerAsync(int usuario, string? estado) => datos.ObtenerDashboardAsync(usuario, estado);
    public async Task<string> CrearAsync(int usuario, CrearMetaFormViewModel formulario)
    {
        var errores = new Dictionary<string, string[]>();
        var nombre = formulario.NombreMeta?.Trim() ?? "";
        if (nombre.Length is 0 or > 100) errores["NombreMeta"] = ["Ingresá un nombre de entre 1 y 100 caracteres."];
        if (!Importe.TryParse(formulario.MontoObjetivo, out var objetivo)) errores["MontoObjetivo"] = ["Ingresá un objetivo mayor a cero, con máximo dos decimales."];
        decimal inicial = 0;
        if (!string.IsNullOrWhiteSpace(formulario.AhorroInicial) && !Importe.TryParse(formulario.AhorroInicial, out inicial, true))
            errores["AhorroInicial"] = ["Ingresá un ahorro inicial válido, con máximo dos decimales."];
        if (inicial > objetivo) errores["AhorroInicial"] = ["El ahorro inicial no puede superar el objetivo."];
        if (formulario.FechaObjetivo?.Date < DateTime.Today) errores["FechaObjetivo"] = ["La fecha objetivo debe ser hoy o posterior."];
        if (errores.Count > 0) throw new ValidacionException(errores);
        var estado = inicial >= objetivo ? "Cumplida" : "Activa";
        await datos.CrearMetaConTransaccionAsync(usuario, nombre, objetivo, formulario.FechaObjetivo?.Date, inicial, estado, "meta");
        return estado;
    }
}
