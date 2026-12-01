using MoneyUp.Services;
using System.Globalization;

namespace MoneyUp.Models;

public class MovimientoListadoItemViewModel
{
    public string MontoTexto => Formato.Moneda(Monto);
    public string MontoDato => Monto.ToString("0.##", CultureInfo.InvariantCulture);
    public string FechaTexto => Formato.Fecha(FechaMovimiento);
    public string TipoClase => TipoMovimiento == 2 ? "meta" : TipoMovimiento == 1 ? "ingreso" : "gasto";
    public string MontoClase => TipoMovimiento == 2 ? "meta" : TipoMovimiento == 1 ? "income" : "expense";
    public string Signo => TipoMovimiento == 2 ? (TipoMovimientoTexto == "Aporte" ? "−" : "+") : TipoMovimiento == 1 ? "+" : "−";

    public int IdMovimiento { get; set; }
    public string Origen { get; set; } = "Movimiento";
    public DateTime FechaMovimiento { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public string TipoMovimientoTexto { get; set; } = "Gasto";
    public int TipoMovimiento { get; set; }
    public decimal Monto { get; set; }
    public string IconoCategoria { get; set; } = "tarjeta";
    public bool TieneAccionesDisponibles { get; set; }
}
