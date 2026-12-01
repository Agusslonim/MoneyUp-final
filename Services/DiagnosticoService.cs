using MoneyUp.Data;
namespace MoneyUp.Services;
public sealed class DiagnosticoService(DiagnosticoDataService datos)
{
    public Task<bool> VerificarAsync() => datos.VerificarAsync();
}
