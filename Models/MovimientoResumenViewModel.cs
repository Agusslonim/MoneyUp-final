using MoneyUp.Services;
using System.Globalization;

namespace MoneyUp.Models;

public class MovimientoResumenViewModel
{
    public string MontoTexto => Formato.Moneda(Monto);
    public string FechaTexto => Formato.Fecha(FechaMovimiento);
    public string Signo => Origen == "Meta" ? (TipoMovimiento == 1 ? "−" : "+") : TipoMovimiento == 1 ? "+" : "−";
    public string MontoClase => Origen == "Meta" ? "meta" : TipoMovimiento == 1 ? "income" : "expense";

    public int IdMovimiento { get; set; }
    public DateTime FechaMovimiento { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public decimal Monto { get; set; }
    public int TipoMovimiento { get; set; }
    public string Icono { get; set; } = "tarjeta";
    public string Color { get; set; } = "gris";
    public string Origen { get; set; } = "Movimiento";
    public bool TieneAccionesDisponibles { get; set; }
}
