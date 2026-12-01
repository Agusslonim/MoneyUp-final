namespace MoneyUp.Models;

public class MovimientoEliminarDetalleViewModel
{
    public int IdMovimiento { get; set; }
    public int IdUsuario { get; set; }
    public string Origen { get; set; } = "Movimiento";
    public bool TipoMovimiento { get; set; }
    public decimal Monto { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
}
