namespace MoneyUp.Services;

public sealed class ValidacionException : Exception
{
    public Dictionary<string, string[]> Errores { get; }
    public ValidacionException(string campo, string mensaje) : this(new() { [campo] = [mensaje] }) { }
    public ValidacionException(Dictionary<string, string[]> errores) : base("Revisá los datos ingresados.") => Errores = errores;
}
