using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using MoneyUp.Models;

namespace MoneyUp.Data;

public sealed class MetaDataService
{
    private readonly SqlConnectionFactory _connectionFactory;

    public MetaDataService(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<MetasIndexViewModel> ObtenerDashboardAsync(int idUsuario, string? estadoFiltro)
    {
        var filtroValido = "Activa";
        if (string.Equals(estadoFiltro, "Cumplida", StringComparison.OrdinalIgnoreCase))
        {
            filtroValido = "Cumplida";
        }

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        var fechaInicioMes = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        var filas = (await connection.QueryAsync<MetaDashboardRow>("dbo.MetaListarDashboard",
            new { IdUsuario = idUsuario }, commandType: CommandType.StoredProcedure)).ToList();
        var metas = new List<MetaItemViewModel>();
        foreach (var fila in filas)
        {
            MetaItemViewModel? meta = null;
            foreach (var existente in metas)
            {
                if (existente.IdMeta == fila.IdMeta)
                {
                    meta = existente;
                    break;
                }
            }

            if (meta == null)
            {
                meta = new MetaItemViewModel
                {
                    IdMeta = fila.IdMeta,
                    Nombre = fila.Nombre,
                    Descripcion = fila.Descripcion,
                    MontoObjetivo = fila.MontoObjetivo,
                    Estado = fila.Estado,
                    Icono = string.IsNullOrWhiteSpace(fila.Icono) ? "meta" : fila.Icono
                };
                metas.Add(meta);
            }

            if (fila.TipoOperacion == "Aporte")
            {
                meta.AhorroActual += fila.MontoMovimiento ?? 0m;
            }
            else if (fila.TipoOperacion == "Retiro")
            {
                meta.AhorroActual -= fila.MontoMovimiento ?? 0m;
            }
        }

        decimal totalAhorrado = 0m;
        decimal sumaProgresos = 0m;
        int metasActivas = 0;
        var metasVisibles = new List<MetaItemViewModel>();
        foreach (var meta in metas)
        {
            if (meta.MontoObjetivo > 0m)
            {
                meta.Porcentaje = meta.AhorroActual / meta.MontoObjetivo * 100m;
            }
            totalAhorrado += meta.AhorroActual;
            if (meta.Estado == "Activa")
            {
                metasActivas++;
                if (meta.MontoObjetivo > 0m && meta.AhorroActual > 0m)
                {
                    if (meta.AhorroActual >= meta.MontoObjetivo)
                    {
                        sumaProgresos += 100m;
                    }
                    else
                    {
                        sumaProgresos += Math.Round(meta.Porcentaje, 6);
                    }
                }
            }
            if (meta.Estado == filtroValido)
            {
                metasVisibles.Add(meta);
            }
        }

        decimal progresoPromedio = 0m;
        if (metasActivas > 0)
        {
            progresoPromedio = sumaProgresos / metasActivas;
        }
        var dashboard = new MetasIndexViewModel
        {
            EstadoFiltro = filtroValido,
            TotalAhorrado = totalAhorrado,
            MetasActivas = metasActivas,
            ProgresoPromedio = progresoPromedio,
            AporteEsteMes = await connection.QuerySingleAsync<decimal?>("dbo.MetaAporteMensual",
                new { IdUsuario = idUsuario, InicioMes = fechaInicioMes, FinMes = fechaInicioMes.AddMonths(1) },
                commandType: CommandType.StoredProcedure) ?? 0m,
            Metas = metasVisibles
        };

        var proximoAportes = (await connection.QueryAsync<AporteProgramadoRow>("dbo.MetaProximosAportes",
            new { IdUsuario = idUsuario, Hoy = DateTime.Today }, commandType: System.Data.CommandType.StoredProcedure)).ToList();


        var aportes = new List<AporteProgramadoViewModel>();
        foreach (var item in proximoAportes)
        {
            aportes.Add(new AporteProgramadoViewModel
            {
                IdAporteProgramado = item.IdAporteProgramado,
                IdMeta = item.IdMeta,
                NombreMeta = item.NombreMeta,
                Icono = string.IsNullOrWhiteSpace(item.Icono) ? "meta" : item.Icono,
                FechaProgramada = item.FechaProgramada,
                MontoProgramado = item.MontoProgramado
            });
        }
        dashboard.ProximosAportes = aportes;
        return dashboard;
    }

    private sealed class MetaDashboardRow
    {
        public int IdMeta { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public decimal MontoObjetivo { get; set; }
        public string Estado { get; set; } = string.Empty;
        public string? Icono { get; set; }
        public string? TipoOperacion { get; set; }
        public decimal? MontoMovimiento { get; set; }
    }

    private sealed class AporteProgramadoRow
    {
        public int IdAporteProgramado { get; set; }
        public int IdMeta { get; set; }
        public string NombreMeta { get; set; } = string.Empty;
        public string? Icono { get; set; }
        public DateTime FechaProgramada { get; set; }
        public decimal MontoProgramado { get; set; }
    }
    public async Task CrearMetaConTransaccionAsync(int userId, string nombreMeta, decimal montoObjetivo, DateTime? fechaObjetivo, decimal ahorroInicial, string estadoMeta, string? iconoMeta)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        using var transaction = connection.BeginTransaction(System.Data.IsolationLevel.Serializable);

        var saldoDisponible = await ObtenerSaldoDisponibleParaTransaccionAsync(connection, userId, transaction);
        if (ahorroInicial > 0m && ahorroInicial > saldoDisponible)
        {
            throw new MoneyUp.Services.ValidacionException("AhorroInicial", "El ahorro inicial supera tu saldo disponible actual.");
        }

        var idMeta = await connection.QuerySingleAsync<int>("dbo.MetaCrear",
            new
            {
                IdUsuario = userId,
                NombreMeta = nombreMeta,
                MontoObjetivo = montoObjetivo,
                FechaLimite = fechaObjetivo,
                EstadoMeta = estadoMeta,
                IconoMeta = string.IsNullOrWhiteSpace(iconoMeta) ? "meta" : iconoMeta
            }, transaction: transaction, commandType: System.Data.CommandType.StoredProcedure);

        if (ahorroInicial > 0m)
        {
            await connection.ExecuteAsync("dbo.MetaRegistrarAporte",
                new
                {
                    IdMeta = idMeta,
                    Monto = ahorroInicial,
                    TipoOperacion = "Aporte"
                }, transaction: transaction, commandType: System.Data.CommandType.StoredProcedure);
        }

        transaction.Commit();
    }

    private static async Task<decimal> ObtenerSaldoDisponibleParaTransaccionAsync(SqlConnection connection, int idUsuario, IDbTransaction transaction)
    {
        var args = new { IdUsuario = idUsuario };
        var ingresos = await connection.QuerySingleAsync<decimal?>("dbo.InicioTotalIngresos", args,
            transaction: transaction, commandType: CommandType.StoredProcedure) ?? 0m;
        var gastos = await connection.QuerySingleAsync<decimal?>("dbo.InicioTotalGastos", args,
            transaction: transaction, commandType: CommandType.StoredProcedure) ?? 0m;
        var aportes = await connection.QuerySingleAsync<decimal?>("dbo.InicioTotalAportes", args,
            transaction: transaction, commandType: CommandType.StoredProcedure) ?? 0m;
        var retiros = await connection.QuerySingleAsync<decimal?>("dbo.InicioTotalRetiros", args,
            transaction: transaction, commandType: CommandType.StoredProcedure) ?? 0m;
        return ingresos - gastos - aportes + retiros;
    }
}
