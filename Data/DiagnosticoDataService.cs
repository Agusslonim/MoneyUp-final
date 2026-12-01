using Dapper;
using System.Data;
namespace MoneyUp.Data;
public sealed class DiagnosticoDataService(SqlConnectionFactory fabrica)
{
    public async Task<bool> VerificarAsync()
    {
        await using var conexion = fabrica.CreateConnection();
        await conexion.OpenAsync();
        var nombre = conexion.Database;
        var existe = await conexion.QuerySingleAsync<int>("dbo.DiagnosticoExisteTablaUsuario", commandType: CommandType.StoredProcedure);
        return nombre == "MoneyUp" && existe == 1;
    }
}
