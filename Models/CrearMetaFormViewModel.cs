namespace MoneyUp.Models;

public class CrearMetaFormViewModel
{
    public string NombreMeta { get; set; } = string.Empty;
    public string? MontoObjetivo { get; set; }
    public string? AhorroInicial { get; set; }
    public DateTime? FechaObjetivo { get; set; }
    public string Frecuencia { get; set; } = "Mensual";
    public string? IconoMeta { get; set; } = "meta";
}
