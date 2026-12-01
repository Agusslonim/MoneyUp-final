using MoneyUp.Services;
using System.Globalization;

namespace MoneyUp.Models;

public class InicioViewModel
{
    public string SaldoTexto => Formato.Moneda(SaldoDisponible);
    public bool TieneMetas => Metas.Count > 0;
    public bool TieneMovimientos => UltimosMovimientos.Count > 0;

    public string NombreUsuario { get; set; } = string.Empty;
    public decimal SaldoDisponible { get; set; }
    public List<MovimientoResumenViewModel> UltimosMovimientos { get; set; } = new();
    public List<MetaResumenViewModel> Metas { get; set; } = new();
    public string MensajeUp { get; set; } = "¡Buen trabajo!";
    public string MensajeUpDetalle { get; set; } = "Los consejos personalizados estarán disponibles próximamente.";
}
