using Dapper;
using System.Data;
using Microsoft.Data.SqlClient;
using MoneyUp.Models;

namespace MoneyUp.Data;

public sealed class MovimientoDataService
{
    private readonly SqlConnectionFactory _connectionFactory;

    public MovimientoDataService(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    public async Task<List<CategoriaFiltroViewModel>> ObtenerCategoriasIngresoAsync(int idUsuario, CancellationToken cancellationToken = default)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "dbo.CategoriaListarIngresos";

        return (await connection.QueryAsync<CategoriaFiltroViewModel>(sql, new { IdUsuario = idUsuario }, commandType: System.Data.CommandType.StoredProcedure)).AsList();
    }

    public async Task<CategoriaFiltroViewModel?> ObtenerCategoriaIngresoAutorizadaAsync(int idUsuario, int idCategoria, CancellationToken cancellationToken = default)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "dbo.CategoriaObtenerIngresoAutorizado";

        return await connection.QuerySingleOrDefaultAsync<CategoriaFiltroViewModel>(sql, new
        {
            IdCategoria = idCategoria,
            IdUsuario = idUsuario
        }, commandType: System.Data.CommandType.StoredProcedure);
    }

    public async Task InsertarIngresoAsync(int idUsuario, int idCategoria, decimal monto, DateTime fechaMovimiento, string? descripcion, CancellationToken cancellationToken = default)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "dbo.MovimientoCrearIngreso";

        await connection.ExecuteAsync(sql, new
        {
            IdUsuario = idUsuario,
            IdCategoria = idCategoria,
            Monto = monto,
            FechaMovimiento = fechaMovimiento,
            Descripcion = descripcion
        }, commandType: System.Data.CommandType.StoredProcedure);
    }

    public async Task<List<CategoriaFiltroViewModel>> ObtenerCategoriasGastoAsync(int idUsuario, CancellationToken cancellationToken = default)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "dbo.CategoriaListarGastos";

        return (await connection.QueryAsync<CategoriaFiltroViewModel>(sql, new { IdUsuario = idUsuario }, commandType: System.Data.CommandType.StoredProcedure)).AsList();
    }

    public async Task<CategoriaFiltroViewModel?> ObtenerCategoriaGastoAutorizadaAsync(int idUsuario, int idCategoria, CancellationToken cancellationToken = default)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "dbo.CategoriaObtenerGastoAutorizado";

        return await connection.QuerySingleOrDefaultAsync<CategoriaFiltroViewModel>(sql, new
        {
            IdCategoria = idCategoria,
            IdUsuario = idUsuario
        }, commandType: System.Data.CommandType.StoredProcedure);
    }

    public async Task InsertarGastoAsync(int idUsuario, int idCategoria, decimal monto, DateTime fechaMovimiento, string? descripcion, CancellationToken cancellationToken = default)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "dbo.MovimientoCrearGasto";

        await connection.ExecuteAsync(sql, new
        {
            IdUsuario = idUsuario,
            IdCategoria = idCategoria,
            Monto = monto,
            FechaMovimiento = fechaMovimiento,
            Descripcion = descripcion
        }, commandType: System.Data.CommandType.StoredProcedure);
    }

    public async Task<MovimientoEliminarDetalleViewModel?> ObtenerMovimientoParaEliminarAsync(int idUsuario, int idMovimiento, string? origen = null, CancellationToken cancellationToken = default)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        if (!string.Equals(origen, "Movimiento", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        const string sql = "dbo.MovimientoDetalleParaEliminar";

        return await connection.QuerySingleOrDefaultAsync<MovimientoEliminarDetalleViewModel>(sql, new
        {
            IdMovimiento = idMovimiento,
            IdUsuario = idUsuario
        }, commandType: System.Data.CommandType.StoredProcedure);
    }

    public async Task<int> EliminarMovimientoAsync(int idUsuario, int idMovimiento, string? origen = null, CancellationToken cancellationToken = default)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        if (!string.Equals(origen, "Movimiento", StringComparison.OrdinalIgnoreCase))
        {
            return 0;
        }

        const string sql = "dbo.MovimientoEliminar";

        return await connection.QuerySingleAsync<int>(sql, new
        {
            IdMovimiento = idMovimiento,
            IdUsuario = idUsuario
        }, commandType: System.Data.CommandType.StoredProcedure);
    }

    private const int PageSize = 5;
    private sealed class CategoriaPrincipalResultado
    {
        public int IdCategoria { get; set; }
        public string NombreCategoria { get; set; } = string.Empty;
        public decimal MontoTotal { get; set; }
    }

    private sealed class MovimientoListadoRow
    {
        public int IdMovimiento { get; set; }
        public DateTime FechaMovimiento { get; set; }
        public string? Descripcion { get; set; }
        public string? Categoria { get; set; }
        public bool TipoMovimiento { get; set; }
        public int? IdCategoria { get; set; }
        public decimal Monto { get; set; }
        public string? IconoCategoria { get; set; }
        public string? Origen { get; set; }
        public string? TipoOperacion { get; set; }
        public string? NombreMeta { get; set; }
    }

    public async Task<MovimientosIndexViewModel> ObtenerDashboardAsync(int userId, int? mes, int? anio, string? busqueda, int? categoria, int pagina)
    {
        var currentPage = pagina > 0 ? pagina : 1;
        MovimientosIndexViewModel model;
        {
            await using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            // Los dos listados ya filtran por usuario y devuelven la fecha del movimiento.
            var actividad = await connection.QueryAsync<MovimientoListadoRow>(
                "dbo.InicioListarActividad", new { IdUsuario = userId }, commandType: CommandType.StoredProcedure);
            var aportes = await connection.QueryAsync<MovimientoListadoRow>(
                "dbo.InicioListarAportes", new { IdUsuario = userId }, commandType: CommandType.StoredProcedure);
            var periodos = new List<PeriodoFiltroViewModel>();
            foreach (var fila in actividad.Concat(aportes))
            {
                int year = fila.FechaMovimiento.Year;
                int month = fila.FechaMovimiento.Month;
                bool existe = false;
                int posicion = 0;
                foreach (var periodo in periodos)
                {
                    if (periodo.Anio == year && periodo.Mes == month) existe = true;
                    if (periodo.Anio > year || (periodo.Anio == year && periodo.Mes > month)) posicion++;
                }
                if (!existe) periodos.Insert(posicion, new PeriodoFiltroViewModel { Anio = year, Mes = month });
            }
            int selectedYear = DateTime.Today.Year;
            int selectedMonth = DateTime.Today.Month;
            if (periodos.Count > 0)
            {
                selectedYear = anio ?? periodos[0].Anio;
                if (!periodos.Exists(periodo => periodo.Anio == selectedYear)) selectedYear = periodos[0].Anio;
                selectedMonth = mes ?? periodos.Find(periodo => periodo.Anio == selectedYear)!.Mes;
                if (!periodos.Exists(periodo => periodo.Anio == selectedYear && periodo.Mes == selectedMonth))
                {
                    selectedMonth = periodos.Find(periodo => periodo.Anio == selectedYear)!.Mes;
                }
            }

            model = new MovimientosIndexViewModel
            {
                Mes = selectedMonth,
                Anio = selectedYear,
                Periodos = periodos,
                Busqueda = busqueda,
                CategoriaSeleccionadaId = categoria,
                PaginaActual = currentPage,
                TienePresupuesto = false
            };

            var categorias = await connection.QueryAsync<CategoriaFiltroViewModel>("dbo.CategoriaListarDisponibles", new { IdUsuario = userId }, commandType: System.Data.CommandType.StoredProcedure);

            model.Categorias = categorias.ToList();

            int? categoriaValidada = categoria.HasValue && model.Categorias.Any(x => x.IdCategoria == categoria.Value)
                ? categoria.Value
                : null;

            model.CategoriaSeleccionadaId = categoriaValidada;

            var dateStart = new DateTime(selectedYear, selectedMonth, 1);
            var dateEnd = dateStart.AddMonths(1);

            var ingresosMes = await connection.QuerySingleOrDefaultAsync<decimal?>("dbo.MovimientoIngresosDelPeriodo",
                new { IdUsuario = userId, InicioMes = dateStart, FinMes = dateEnd }, commandType: System.Data.CommandType.StoredProcedure);
            model.IngresosMes = ingresosMes ?? 0m;

            var gastosMes = await connection.QuerySingleOrDefaultAsync<decimal?>("dbo.MovimientoGastosDelPeriodo",
                new { IdUsuario = userId, InicioMes = dateStart, FinMes = dateEnd }, commandType: System.Data.CommandType.StoredProcedure);
            model.GastosMes = gastosMes ?? 0m;

            var argsSaldo = new { IdUsuario = userId };
            var ingresosHistoricos = await connection.QuerySingleAsync<decimal?>("dbo.InicioTotalIngresos", argsSaldo, commandType: CommandType.StoredProcedure) ?? 0m;
            var gastosHistoricos = await connection.QuerySingleAsync<decimal?>("dbo.InicioTotalGastos", argsSaldo, commandType: CommandType.StoredProcedure) ?? 0m;
            var aportesHistoricos = await connection.QuerySingleAsync<decimal?>("dbo.InicioTotalAportes", argsSaldo, commandType: CommandType.StoredProcedure) ?? 0m;
            var retirosHistoricos = await connection.QuerySingleAsync<decimal?>("dbo.InicioTotalRetiros", argsSaldo, commandType: CommandType.StoredProcedure) ?? 0m;
            model.SaldoActual = ingresosHistoricos - gastosHistoricos - aportesHistoricos + retirosHistoricos;

            var categoriaPrincipal = (await connection.QueryAsync<CategoriaPrincipalResultado>("dbo.MovimientoCategoriaPrincipal",
                new { IdUsuario = userId, InicioMes = dateStart, FinMes = dateEnd }, commandType: System.Data.CommandType.StoredProcedure)).FirstOrDefault();

            if (categoriaPrincipal is null || model.GastosMes == 0)
            {
                model.CategoriaPrincipalNombre = "Sin gastos";
                model.CategoriaPrincipalMonto = 0m;
                model.CategoriaPrincipalPorcentaje = 0m;
            }
            else
            {
                model.CategoriaPrincipalNombre = categoriaPrincipal.NombreCategoria;
                model.CategoriaPrincipalMonto = categoriaPrincipal.MontoTotal;
                model.CategoriaPrincipalPorcentaje = model.GastosMes == 0 ? 0m : Math.Round((model.CategoriaPrincipalMonto / model.GastosMes) * 100m, 2);
            }

            var presupuesto = (await connection.QueryAsync<dynamic>("dbo.PresupuestoObtenerMensual",
                new { IdUsuario = userId, Mes = selectedMonth, Anio = selectedYear }, commandType: System.Data.CommandType.StoredProcedure)).FirstOrDefault();

            if (presupuesto != null)
            {
                model.TienePresupuesto = true;
                model.PresupuestoLimite = (decimal)presupuesto.MontoLimite;
                model.PresupuestoGastado = model.GastosMes;
                model.PresupuestoRestante = model.PresupuestoLimite - model.PresupuestoGastado;

                if (model.PresupuestoLimite == 0m)
                {
                    model.PresupuestoUtilizadoPorcentaje = 0m;
                    model.PresupuestoMensaje = model.PresupuestoGastado > 0m ? $"Superaste tu presupuesto por {model.PresupuestoGastado:C}." : "No registraste gastos para este mes.";
                }
                else
                {
                    model.PresupuestoUtilizadoPorcentaje = (model.PresupuestoGastado / model.PresupuestoLimite) * 100m;
                    model.PresupuestoMensaje = model.PresupuestoRestante >= 0
                        ? $"Te quedan {model.PresupuestoRestante:C} para este mes."
                        : $"Superaste tu presupuesto por {Math.Abs(model.PresupuestoRestante):C}.";
                }
            }
            else
            {
                model.TienePresupuesto = false;
                model.PresupuestoMensaje = "No definiste un presupuesto para este mes.";
            }

            var categoriasGasto = await connection.QueryAsync<dynamic>("dbo.MovimientoGastoPorCategoria",
                new { IdUsuario = userId, InicioMes = dateStart, FinMes = dateEnd }, commandType: System.Data.CommandType.StoredProcedure);

            var gastoTotalMes = model.GastosMes;
            var resumenGasto = categoriasGasto.Select((x, index) =>
            {
                var monto = (decimal)x.MontoTotal;
                var porcentaje = gastoTotalMes == 0 ? 0m : Math.Round((monto / gastoTotalMes) * 100m, 2);
                var palette = new[] { "#7C3AED", "#7ADFF0", "#FFB067", "#A78BFA", "#60D5ED", "#C4B5FD", "#FBBF24", "#F59E0B" };
                return new MovimientoCategoriaResumenViewModel
                {
                    IdCategoria = (int)x.IdCategoria,
                    NombreCategoria = (string)x.NombreCategoria,
                    Monto = monto,
                    Porcentaje = porcentaje,
                    Color = palette[((int)x.IdCategoria % palette.Length + palette.Length) % palette.Length]
                };
            }).ToList();
            model.GastosPorCategoria = resumenGasto;

            var filtros = new { IdUsuario = userId, InicioMes = dateStart, FinMes = dateEnd };
            var movimientosComunes = await connection.QueryAsync<MovimientoListadoRow>(
                "dbo.HistorialListarMovimientos", filtros, commandType: CommandType.StoredProcedure);
            var movimientosMetas = categoriaValidada.HasValue
                ? Enumerable.Empty<MovimientoListadoRow>()
                : await connection.QueryAsync<MovimientoListadoRow>(
                    "dbo.HistorialListarMetas", filtros, commandType: CommandType.StoredProcedure);
            var searchText = busqueda?.Trim();
            var historial = movimientosComunes.Concat(movimientosMetas.Select(x =>
            {
                var aporte = string.Equals(x.TipoOperacion, "Aporte", StringComparison.OrdinalIgnoreCase);
                x.Descripcion = (aporte ? "Aporte a meta: " : "Retiro de meta: ") + x.NombreMeta;
                x.Categoria = aporte ? "Aporte" : "Retiro";
                return x;
            }))
                .Where(x => (!categoriaValidada.HasValue || x.IdCategoria == categoriaValidada)
                    && (string.IsNullOrWhiteSpace(searchText)
                        || (x.Descripcion?.Contains(searchText, StringComparison.OrdinalIgnoreCase) ?? false)
                        || (x.Categoria?.Contains(searchText, StringComparison.OrdinalIgnoreCase) ?? false)
                        || (x.NombreMeta?.Contains(searchText, StringComparison.OrdinalIgnoreCase) ?? false)))
                .OrderByDescending(x => x.FechaMovimiento)
                .ThenByDescending(x => x.IdMovimiento)
                .ThenByDescending(x => x.Origen, StringComparer.Ordinal)
                .ToList();
            var totalCount = historial.Count;
            var totalPaginas = totalCount == 0 ? 1 : (int)Math.Ceiling(totalCount / (double)PageSize);
            currentPage = Math.Clamp(currentPage, 1, totalPaginas);
            model.PaginaActual = currentPage;
            var pageSkip = (currentPage - 1) * PageSize;
            var items = historial.Skip(pageSkip).Take(PageSize);

            var listado = items.Select(x =>
            {
                var origen = x.Origen;

                if (origen is null)
                {
                    throw new InvalidOperationException("El origen del movimiento es nulo.");
                }

                if (!string.Equals(origen, "Movimiento", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(origen, "Meta", StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException("El origen del movimiento es inválido.");
                }

                var esMeta = string.Equals(origen, "Meta", StringComparison.OrdinalIgnoreCase);
                var tipoMovimiento = x.TipoMovimiento;
                var tipoTexto = esMeta
                    ? (string.Equals(x.TipoOperacion, "Aporte", StringComparison.OrdinalIgnoreCase) ? "Aporte" : "Retiro")
                    : (tipoMovimiento ? "Ingreso" : "Gasto");
                var categoriaTexto = esMeta
                    ? tipoTexto
                    : (!string.IsNullOrWhiteSpace(x.Categoria) ? x.Categoria : "General");
                var descripcionTexto = !string.IsNullOrWhiteSpace(x.Descripcion)
                    ? x.Descripcion
                    : (esMeta ? (tipoTexto == "Aporte" ? "Aporte a meta" : "Retiro de meta") : categoriaTexto);

                return new MovimientoListadoItemViewModel
                {
                    IdMovimiento = x.IdMovimiento,
                    Origen = origen,
                    FechaMovimiento = x.FechaMovimiento,
                    Descripcion = descripcionTexto,
                    Categoria = categoriaTexto,
                    TipoMovimiento = esMeta ? 2 : (tipoMovimiento ? 1 : 0),
                    TipoMovimientoTexto = tipoTexto,
                    Monto = x.Monto,
                    IconoCategoria = string.IsNullOrWhiteSpace(x.IconoCategoria) ? (esMeta ? "meta" : "tarjeta") : x.IconoCategoria,
                    TieneAccionesDisponibles = !esMeta
                };
            }).ToList();
            model.Movimientos = listado;
            model.TotalResultados = totalCount;
            model.TotalPaginas = totalPaginas;
            model.MostrandoDesde = totalCount == 0 ? 0 : pageSkip + 1;
            model.MostrandoHasta = totalCount == 0 ? 0 : Math.Min(pageSkip + PageSize, totalCount);
        }
        return model;
    }

}
