using MoneyUp.Services;
using System.Globalization;

namespace MoneyUp.Models;

public class MovimientosIndexViewModel
{
    public string SaldoActualTexto => Formato.Moneda(SaldoActual);
    public string IngresosMesTexto => Formato.Moneda(IngresosMes);
    public string GastosMesTexto => Formato.Moneda(GastosMes);
    public string CategoriaPrincipalMontoTexto => Formato.Moneda(CategoriaPrincipalMonto);
    public string CategoriaPrincipalPorcentajeTexto => Formato.Numero(CategoriaPrincipalPorcentaje);
    public string PresupuestoLimiteTexto => Formato.Moneda(PresupuestoLimite);
    public string PresupuestoGastadoTexto => Formato.Moneda(PresupuestoGastado);
    public string PresupuestoPorcentajeTexto => Formato.Numero(PresupuestoUtilizadoPorcentaje);
    public string PresupuestoAncho => Formato.Css(PresupuestoUtilizadoPorcentaje);
    public string ContadorTexto => $"Mostrando {Movimientos.Count} de {TotalResultados} movimientos";
    public bool TieneAnterior => PaginaActual > 1;
    public bool TieneSiguiente => PaginaActual < TotalPaginas;
    public int PaginaAnterior => PaginaActual - 1;
    public int PaginaSiguiente => PaginaActual + 1;
    public bool TieneBusqueda => !string.IsNullOrWhiteSpace(Busqueda) || CategoriaSeleccionadaId.HasValue;
    public bool TieneFiltros => TieneBusqueda || Mes != DateTime.Today.Month || Anio != DateTime.Today.Year;
    public bool TieneGastos => GastosPorCategoria.Count > 0;
    public List<OpcionFiltro> Meses
    {
        get
        {
            var opciones = new List<OpcionFiltro>();
            foreach (var periodo in Periodos)
            {
                if (periodo.Anio == Anio)
                {
                    opciones.Add(new OpcionFiltro(periodo.Mes, Formato.Cultura.DateTimeFormat.GetMonthName(periodo.Mes), periodo.Mes == Mes));
                }
            }
            return opciones;
        }
    }
    public List<OpcionFiltro> Anios
    {
        get
        {
            var opciones = new List<OpcionFiltro>();
            foreach (var periodo in Periodos)
            {
                if (!opciones.Exists(opcion => opcion.Valor == periodo.Anio))
                {
                    opciones.Add(new OpcionFiltro(periodo.Anio, periodo.Anio.ToString(), periodo.Anio == Anio));
                }
            }
            return opciones;
        }
    }
    public List<OpcionFiltro> OpcionesCategoria => Categorias.Select(c => new OpcionFiltro(c.IdCategoria, c.NombreCategoria, c.IdCategoria == CategoriaSeleccionadaId)).ToList();
    public string DonutFondo
    {
        get
        {
            if (GastosMes <= 0 || GastosPorCategoria.Count == 0) return "#F3F4F6";
            var segmentos = new List<string>(); decimal acumulado = 0;
            foreach (var categoria in GastosPorCategoria)
            {
                var inicio = acumulado / GastosMes * 100;
                acumulado += categoria.Monto;
                var fin = categoria == GastosPorCategoria[^1] ? 100 : acumulado / GastosMes * 100;
                segmentos.Add($"{categoria.Color} {Formato.Css(inicio)}% {Formato.Css(fin)}%");
            }
            return "conic-gradient(" + string.Join(", ", segmentos) + ")";
        }
    }

    public int Mes { get; set; }
    public int Anio { get; set; }
    public string? Busqueda { get; set; }
    public int? CategoriaSeleccionadaId { get; set; }
    public List<PeriodoFiltroViewModel> Periodos { get; set; } = new();

    public decimal SaldoActual { get; set; }
    public decimal IngresosMes { get; set; }
    public decimal GastosMes { get; set; }
    public string CategoriaPrincipalNombre { get; set; } = "Sin gastos";
    public decimal CategoriaPrincipalMonto { get; set; }
    public decimal CategoriaPrincipalPorcentaje { get; set; }
    public bool TieneCategoriaPrincipal => !string.IsNullOrWhiteSpace(CategoriaPrincipalNombre) && CategoriaPrincipalNombre != "Sin gastos";

    public decimal PresupuestoLimite { get; set; }
    public decimal PresupuestoGastado { get; set; }
    public decimal PresupuestoRestante { get; set; }
    public decimal PresupuestoUtilizadoPorcentaje { get; set; }
    public bool TienePresupuesto { get; set; }
    public string PresupuestoMensaje { get; set; } = "No definiste un presupuesto para este mes.";

    public List<CategoriaFiltroViewModel> Categorias { get; set; } = new();
    public List<MovimientoCategoriaResumenViewModel> GastosPorCategoria { get; set; } = new();
    public List<MovimientoListadoItemViewModel> Movimientos { get; set; } = new();

    public int PaginaActual { get; set; } = 1;
    public int TotalPaginas { get; set; }
    public int TotalResultados { get; set; }
    public int MostrandoDesde { get; set; }
    public int MostrandoHasta { get; set; }
    public string MostrandoTexto => TotalResultados == 0
        ? "No hay movimientos para mostrar."
        : $"Mostrando {MostrandoDesde} de {TotalResultados} movimientos";
    public bool HayResultados => TotalResultados > 0;
}
