namespace MoneyUp.Models;

public class RegistrarIngresoFormViewModel
{
    public string? Monto { get; set; }
    public string? Descripcion { get; set; }
    public int? IdCategoria { get; set; }
    public DateTime? FechaMovimiento { get; set; }
    public string Repeticion { get; set; } = "unico";
    public List<CategoriaFiltroViewModel> CategoriasDisponibles { get; set; } = new();
}
