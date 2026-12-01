namespace MoneyUp.Models;

public class PeriodoFiltroViewModel
{
    public int Mes { get; set; }
    public int Anio { get; set; }
    public string NombreMes => Services.Formato.Cultura.DateTimeFormat.GetMonthName(Mes);
}
