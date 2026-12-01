using MoneyUp.Services;
using System.Globalization;

namespace MoneyUp.Models;

public class MetaItemViewModel
{
    public int IdMeta { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public decimal MontoObjetivo { get; set; }
    public decimal AhorroActual { get; set; }
    public decimal Porcentaje { get; set; }
    public decimal PorcentajeVisual => Math.Clamp(Porcentaje, 0m, 100m);
    public string Estado { get; set; } = "Activa";
    public string Icono { get; set; } = "meta";
    public string PorcentajeTexto =>
        Porcentaje <= 0m ? "0%" :
        Porcentaje > 0m && Porcentaje < 0.01m ? "<0,01%" :
        Porcentaje.ToString("0.##", System.Globalization.CultureInfo.GetCultureInfo("es-AR")) + "%";

    public string ObjetivoTexto => Formato.Moneda(MontoObjetivo);
    public string AhorroTexto => Formato.Moneda(AhorroActual);
    public string Ancho => Formato.Css(Porcentaje);
    public string IconoClase => Formato.Icono(Icono);
}
