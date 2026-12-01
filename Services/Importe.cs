using System.Globalization;
using System.Text.RegularExpressions;
namespace MoneyUp.Services;

public static class Importe
{
    public static bool TryParse(string? texto, out decimal monto, bool permitirCero = false)
    {
        monto = 0;
        if (string.IsNullOrWhiteSpace(texto)) return false;
        var valor = texto.Trim().Replace("$", "").Replace(" ", "");
        if (Regex.IsMatch(valor, @"^\d{1,3}(\.\d{3})+(,\d{1,2})?$"))
            valor = valor.Replace(".", "").Replace(',', '.');
        else if (Regex.IsMatch(valor, @"^\d+(,\d{1,2})?$"))
            valor = valor.Replace(',', '.');
        else if (!Regex.IsMatch(valor, @"^\d+\.\d{1,2}$")) return false;
        return decimal.TryParse(valor, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out monto)
            && monto <= 9999999999999999.99m && (permitirCero ? monto >= 0 : monto > 0);
    }
}
