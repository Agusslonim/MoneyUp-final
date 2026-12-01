using MoneyUp.Data;
using MoneyUp.Models;
namespace MoneyUp.Services;

public sealed class MovimientoService(MovimientoDataService datos)
{
    public async Task<MovimientosIndexViewModel> ObtenerAsync(int usuario, int? mes, int? anio, string? busqueda, int? categoria, int pagina)
    {
        if (mes is < 1 or > 12) throw new ValidacionException("mes", "El mes debe estar entre 1 y 12.");
        if (anio is < 1 or > 9998) throw new ValidacionException("anio", "El año debe estar entre 1 y 9998.");
        if (busqueda?.Length > 200) throw new ValidacionException("busqueda", "La búsqueda no puede superar 200 caracteres.");
        return await datos.ObtenerDashboardAsync(usuario, mes, anio, busqueda, categoria, pagina);
    }

    public List<CategoriaFiltroViewModel> CategoriasIngreso(MovimientosIndexViewModel pagina) => pagina.Categorias.Where(c => c.TipoCategoria == "Ingreso").ToList();
    public List<CategoriaFiltroViewModel> CategoriasGasto(MovimientosIndexViewModel pagina) => pagina.Categorias.Where(c => c.TipoCategoria == "Gasto").ToList();

    public async Task RegistrarAsync(int usuario, RegistrarIngresoFormViewModel formulario, bool ingreso)
    {
        var errores = new Dictionary<string, string[]>();
        if (!Importe.TryParse(formulario.Monto, out var monto)) errores["Monto"] = ["Ingresá un monto mayor a cero, con máximo dos decimales."];
        var descripcion = formulario.Descripcion?.Trim();
        if (descripcion == "") descripcion = null;
        if (descripcion?.Length > 500) errores["Descripcion"] = ["El nombre no puede superar 500 caracteres."];
        if (formulario.IdCategoria is not > 0) errores["IdCategoria"] = ["Seleccioná una categoría."];
        if (formulario.FechaMovimiento is null || formulario.FechaMovimiento.Value.Date > DateTime.Today)
            errores["FechaMovimiento"] = ["Ingresá una fecha válida que no sea futura."];
        if (formulario.Repeticion != "unico") errores["Repeticion"] = ["Por ahora solo se admiten movimientos únicos."];
        if (errores.Count > 0) throw new ValidacionException(errores);
        var categoria = ingreso
            ? await datos.ObtenerCategoriaIngresoAutorizadaAsync(usuario, formulario.IdCategoria!.Value)
            : await datos.ObtenerCategoriaGastoAutorizadaAsync(usuario, formulario.IdCategoria!.Value);
        if (categoria is null) throw new ValidacionException("IdCategoria", "La categoría no está disponible para este usuario y tipo de movimiento.");
        if (ingreso) await datos.InsertarIngresoAsync(usuario, categoria.IdCategoria, monto, formulario.FechaMovimiento!.Value.Date, descripcion);
        else await datos.InsertarGastoAsync(usuario, categoria.IdCategoria, monto, formulario.FechaMovimiento!.Value.Date, descripcion);
    }

    public async Task EliminarAsync(int usuario, int id, string? origen)
    {
        if (id <= 0 || !string.Equals(origen, "Movimiento", StringComparison.Ordinal))
            throw new ValidacionException("", "Este registro no se puede eliminar desde Movimientos.");
        if (await datos.EliminarMovimientoAsync(usuario, id, origen) != 1)
            throw new ValidacionException("", "El movimiento no está disponible o ya fue eliminado.");
    }
}
