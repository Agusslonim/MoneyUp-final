using MoneyUp.Data;
using MoneyUp.Models;
namespace MoneyUp.Services;
public sealed class InicioService(UsuarioDataService datos)
{
    public async Task<InicioViewModel?> ObtenerAsync(int usuarioId)
    {
        var usuario = await datos.ObtenerPorIdAsync(usuarioId);
        if (usuario is null) return null;
        var resumen = await datos.ObtenerResumenAsync(usuarioId);
        return new InicioViewModel { NombreUsuario = usuario.NombreCompleto, SaldoDisponible = resumen.SaldoDisponible,
            UltimosMovimientos = resumen.UltimosMovimientos, Metas = resumen.Metas };
    }
}
