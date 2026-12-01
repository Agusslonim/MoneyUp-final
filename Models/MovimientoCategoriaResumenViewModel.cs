using MoneyUp.Services;
using System.Globalization;

namespace MoneyUp.Models;

public class MovimientoCategoriaResumenViewModel
{
 public string PorcentajeTexto => Formato.Numero(Porcentaje); 

    public int IdCategoria { get; set; }
    public string NombreCategoria { get; set; } = string.Empty;
    public decimal Monto { get; set; }
    public decimal Porcentaje { get; set; }
    public string Color { get; set; } = "#7C3AED";
}
