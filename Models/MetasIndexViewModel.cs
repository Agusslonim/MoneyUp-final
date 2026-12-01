using MoneyUp.Services;
using System.Globalization;

namespace MoneyUp.Models;

public class MetasIndexViewModel
{
    public string EstadoFiltro { get; set; } = "Activa";
    public decimal TotalAhorrado { get; set; }
    public int MetasActivas { get; set; }
    public decimal ProgresoPromedio { get; set; }
    public decimal AporteEsteMes { get; set; }
    public List<MetaItemViewModel> Metas { get; set; } = new();
    public List<AporteProgramadoViewModel> ProximosAportes { get; set; } = new();
    public CrearMetaFormViewModel MetaForm { get; set; } = new();

    public string TotalAhorradoTexto => Formato.Moneda(TotalAhorrado);
    public string AporteEsteMesTexto => Formato.Moneda(AporteEsteMes);
    public string ProgresoTexto => Formato.Numero(ProgresoPromedio);
    public string ActivasClase => EstadoFiltro == "Activa" ? "active" : "";
    public string CumplidasClase => EstadoFiltro == "Cumplida" ? "active" : "";
    public string VacioTexto => EstadoFiltro == "Activa" ? "Todavía no tenés metas activas." : "Todavía no tenés metas cumplidas.";
    public bool TieneMetas => Metas.Count > 0;
    public bool TieneAportes => ProximosAportes.Count > 0;
}
