using MoneyUp.Services;
using System.Globalization;

namespace MoneyUp.Models;

public class AporteProgramadoViewModel
{
    public int IdAporteProgramado { get; set; }
    public int IdMeta { get; set; }
    public string NombreMeta { get; set; } = string.Empty;
    public string Icono { get; set; } = "meta";
    public DateTime FechaProgramada { get; set; }
    public decimal MontoProgramado { get; set; }

    public string MontoTexto => Formato.Moneda(MontoProgramado);
    public string FechaTexto => Formato.Fecha(FechaProgramada);
    public string IconoClase => Formato.Icono(Icono);
}
