using System.Globalization;
namespace MoneyUp.Services;
public static class Formato
{
    public static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("es-AR");
    public static string Moneda(decimal valor) => valor.ToString("C", Cultura);
    public static string Numero(decimal valor) => valor.ToString("0.##", Cultura);
    public static string Css(decimal valor) => Math.Clamp(valor, 0, 100).ToString("0.####################", CultureInfo.InvariantCulture);
    public static string Porcentaje(decimal valor) => valor <= 0 ? "0%" : valor < 0.01m ? "<0,01%" : Numero(valor) + "%";
    public static string Fecha(DateTime valor) => valor.ToString("dd 'de' MMMM", Cultura);
    public static string Icono(string? valor) => valor is "meta" or "objetivo" or "idea" or "dinero" or "viaje" or "estrella" ? valor : "meta";
}
