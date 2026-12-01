using Dapper;
using Microsoft.Data.SqlClient;
using MoneyUp.Models;

namespace MoneyUp.Data;

public sealed class UsuarioDataService
{
    private readonly SqlConnectionFactory _connectionFactory;

    public UsuarioDataService(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    public async Task<bool> ExisteEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = email.Trim();

        if (string.IsNullOrWhiteSpace(normalizedEmail))
        {
            return false;
        }

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var exists = await connection.QuerySingleAsync<int>(
            "dbo.UsuarioEmailExiste",
            new { Email = normalizedEmail }, commandType: System.Data.CommandType.StoredProcedure);

        return exists > 0;
    }

    public async Task<Usuario?> ObtenerPorEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = email.Trim();

        if (string.IsNullOrWhiteSpace(normalizedEmail))
        {
            return null;
        }

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "dbo.UsuarioObtenerPorEmail";

        return await connection.QuerySingleOrDefaultAsync<Usuario>(sql, new { Email = normalizedEmail }, commandType: System.Data.CommandType.StoredProcedure);
    }

    public async Task<Usuario?> ObtenerPorIdAsync(int idUsuario, CancellationToken cancellationToken = default)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "dbo.UsuarioObtenerPorId";

        return await connection.QuerySingleOrDefaultAsync<Usuario>(sql, new { IdUsuario = idUsuario }, commandType: System.Data.CommandType.StoredProcedure);
    }

    public async Task<int> RegistrarAsync(CuentaRegistroViewModel model, string passwordHash, CancellationToken cancellationToken = default)
    {
        var nombre = model.NombreCompleto.Trim();
        var email = model.Email.Trim();

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "dbo.UsuarioCrear";

        return await connection.QuerySingleAsync<int>(sql, new
        {
            NombreCompleto = nombre,
            Email = email,
            ContrasenaHash = passwordHash
        }, commandType: System.Data.CommandType.StoredProcedure);
    }

    public async Task ActualizarHashAsync(int idUsuario, string passwordHash, CancellationToken cancellationToken = default)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "dbo.UsuarioActualizarHash";

        await connection.ExecuteAsync(sql, new { IdUsuario = idUsuario, ContrasenaHash = passwordHash }, commandType: System.Data.CommandType.StoredProcedure);
    }

    public async Task<(decimal SaldoDisponible, List<MovimientoResumenViewModel> UltimosMovimientos, List<MetaResumenViewModel> Metas)> ObtenerResumenAsync(int idUsuario, CancellationToken cancellationToken = default)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var movimientosComunes = await connection.QueryAsync<MovimientoBaseDto>("dbo.InicioListarActividad",
            new { IdUsuario = idUsuario }, commandType: System.Data.CommandType.StoredProcedure);
        var movimientosMetas = await connection.QueryAsync<MovimientoMetaDto>("dbo.InicioListarAportes",
            new { IdUsuario = idUsuario }, commandType: System.Data.CommandType.StoredProcedure);
        var movimientos = movimientosComunes.Concat(movimientosMetas.Select(mm => new MovimientoBaseDto
            {
                IdMovimiento = mm.IdMovimiento,
                IdUsuario = mm.IdUsuario,
                TipoMovimiento = mm.TipoOperacion == "Aporte" ? 1 : 0,
                Monto = mm.Monto,
                FechaMovimiento = mm.FechaMovimiento,
                Categoria = mm.Categoria,
                Descripcion = mm.TipoOperacion == "Aporte" ? "Aporte a meta" : "Retiro de meta",
                Origen = "Meta"
            }))
            .OrderByDescending(x => x.FechaMovimiento)
            .ThenByDescending(x => x.IdMovimiento)
            .ThenByDescending(x => x.Origen)
            .Take(5).ToList();

        var ingresos = await connection.QuerySingleAsync<decimal?>("dbo.InicioTotalIngresos", new { IdUsuario = idUsuario }, commandType: System.Data.CommandType.StoredProcedure);

        var gastos = await connection.QuerySingleAsync<decimal?>("dbo.InicioTotalGastos", new { IdUsuario = idUsuario }, commandType: System.Data.CommandType.StoredProcedure);

        var aportes = await connection.QuerySingleAsync<decimal?>("dbo.InicioTotalAportes", new { IdUsuario = idUsuario }, commandType: System.Data.CommandType.StoredProcedure);

        var retiros = await connection.QuerySingleAsync<decimal?>("dbo.InicioTotalRetiros", new { IdUsuario = idUsuario }, commandType: System.Data.CommandType.StoredProcedure);

        var saldoDisponible = (ingresos ?? 0m) - (gastos ?? 0m) - (aportes ?? 0m) + (retiros ?? 0m);

        var ultimosMovimientos = movimientos
            .Select(m => new MovimientoResumenViewModel
            {
                IdMovimiento = m.IdMovimiento,
                FechaMovimiento = m.FechaMovimiento,
                Descripcion = string.IsNullOrWhiteSpace(m.Descripcion) ? (m.Categoria ?? "General") : m.Descripcion,
                Categoria = string.IsNullOrWhiteSpace(m.Categoria) ? "General" : m.Categoria,
                Monto = m.Monto,
                TipoMovimiento = m.TipoMovimiento,
                Icono = string.Equals(m.Origen, "Meta", StringComparison.OrdinalIgnoreCase) ? "meta" : IconoPorCategoria(m.Categoria),
                Color = "gris",
                Origen = string.Equals(m.Origen, "Meta", StringComparison.OrdinalIgnoreCase) ? "Meta" : "Movimiento",
                TieneAccionesDisponibles = false
            })
            .ToList();

        var metasFilas = await connection.QueryAsync<MetaAhorroDto>("dbo.InicioListarMetas",
            new { IdUsuario = idUsuario }, commandType: System.Data.CommandType.StoredProcedure);
        var metas = metasFilas.GroupBy(x => x.IdMeta)
            .Select(g => new MetaDto
            {
                IdMeta = g.Key, Nombre = g.First().Nombre,
                MontoObjetivo = g.First().MontoObjetivo, Estado = g.First().Estado,
                AhorroActual = g.Sum(x => x.TipoOperacion == "Aporte" ? x.MontoMovimiento ?? 0m
                    : x.TipoOperacion == "Retiro" ? -(x.MontoMovimiento ?? 0m) : 0m)
            })
            .OrderBy(x => x.Estado == "Activa" ? 0 : 1).ThenBy(x => x.IdMeta).Take(3);

        var metasResumen = new List<MetaResumenViewModel>();

        foreach (var meta in metas)
        {
            var ahorroBruto = meta.AhorroActual;

            var objetivo = meta.MontoObjetivo;
            var porcentaje = objetivo > 0m ? (ahorroBruto / objetivo) * 100m : 0m;

            metasResumen.Add(new MetaResumenViewModel
            {
                IdMeta = meta.IdMeta,
                Nombre = meta.Nombre,
                MontoObjetivo = meta.MontoObjetivo,
                AhorroActual = ahorroBruto,
                Porcentaje = porcentaje,
                Estado = meta.Estado,
                Icono = "meta"
            });
        }

        return (saldoDisponible, ultimosMovimientos, metasResumen);
    }

    private static string IconoPorCategoria(string? categoria)
    {
        if (string.IsNullOrWhiteSpace(categoria))
        {
            return "tarjeta";
        }

        return categoria.Trim().ToLowerInvariant() switch
        {
            "cocina" => "carrito",
            "comida" => "carrito",
            "transporte" => "carrito",
            "salud" => "salud",
            "vivienda" => "alquiler",
            "ocio" => "idea",
            "educacion" => "libro",
            "sueldo" => "dinero",
            _ => "tarjeta"
        };
    }

    private sealed class MovimientoMetaDto
    {
        public int IdMovimiento { get; set; }
        public int IdUsuario { get; set; }
        public string TipoOperacion { get; set; } = string.Empty;
        public decimal Monto { get; set; }
        public DateTime FechaMovimiento { get; set; }
        public string? Categoria { get; set; }
    }

    private sealed class MetaAhorroDto
    {
        public int IdMeta { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal MontoObjetivo { get; set; }
        public string Estado { get; set; } = string.Empty;
        public string? TipoOperacion { get; set; }
        public decimal? MontoMovimiento { get; set; }
    }

    private sealed class MovimientoBaseDto
    {
        public int IdMovimiento { get; set; }
        public int IdUsuario { get; set; }
        public int TipoMovimiento { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaMovimiento { get; set; }
        public int? IdCategoria { get; set; }
        public string? Categoria { get; set; }
        public string? Descripcion { get; set; }
        public string Origen { get; set; } = "Movimiento";
    }

    private sealed class MetaDto
    {
        public int IdMeta { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal MontoObjetivo { get; set; }
        public int IdUsuario { get; set; }
        public string Estado { get; set; } = string.Empty;
        public decimal AhorroActual { get; set; }
    }
}
