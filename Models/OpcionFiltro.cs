using MoneyUp.Services;
using System.Globalization;

namespace MoneyUp.Models;

public class OpcionFiltro
{
    public int Valor { get; set; }
    public string Texto { get; set; }
    public bool Seleccionada { get; set; }

    public OpcionFiltro(int valor, string texto, bool seleccionada)
    {
        Valor = valor;
        Texto = texto;
        Seleccionada = seleccionada;
    }
}
