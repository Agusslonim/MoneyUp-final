USE [MoneyUp];
GO

CREATE OR ALTER PROCEDURE dbo.UsuarioEmailExiste
    @Email nvarchar(254)
AS
BEGIN
    SELECT COUNT(*) FROM dbo.Usuario WHERE Email = @Email;
END;
GO

CREATE OR ALTER PROCEDURE dbo.UsuarioObtenerPorEmail
    @Email nvarchar(254)
AS
BEGIN
    SELECT IdUsuario, NombreCompleto, Email, ContrasenaHash, FechaNacimiento, FechaRegistro FROM dbo.Usuario WHERE Email = @Email;
END;
GO

CREATE OR ALTER PROCEDURE dbo.UsuarioObtenerPorId
    @IdUsuario int
AS
BEGIN
    SELECT IdUsuario, NombreCompleto, Email, ContrasenaHash, FechaNacimiento, FechaRegistro FROM dbo.Usuario WHERE IdUsuario = @IdUsuario;
END;
GO

CREATE OR ALTER PROCEDURE dbo.UsuarioCrear
    @NombreCompleto nvarchar(150),
    @Email nvarchar(254),
    @ContrasenaHash nvarchar(500)
AS
BEGIN
    INSERT INTO dbo.Usuario (NombreCompleto, Email, ContrasenaHash) VALUES (@NombreCompleto, @Email, @ContrasenaHash);
    SELECT IdUsuario FROM dbo.Usuario WHERE Email = @Email;
END;
GO

CREATE OR ALTER PROCEDURE dbo.UsuarioActualizarHash
    @ContrasenaHash nvarchar(500),
    @IdUsuario int
AS
BEGIN
    UPDATE dbo.Usuario SET ContrasenaHash = @ContrasenaHash WHERE IdUsuario = @IdUsuario;
END;
GO

CREATE OR ALTER PROCEDURE dbo.InicioListarActividad
    @IdUsuario int
AS
BEGIN
    SELECT m.IdMovimiento, m.IdUsuario, m.TipoMovimiento, m.Monto, m.FechaMovimiento, m.IdCategoria, c.NombreCategoria AS Categoria, m.Descripcion, 'Movimiento' AS Origen FROM dbo.Movimiento m LEFT JOIN dbo.Categoria c ON c.IdCategoria = m.IdCategoria WHERE m.IdUsuario = @IdUsuario ORDER BY m.FechaMovimiento DESC, m.IdMovimiento DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.InicioTotalIngresos
    @IdUsuario int
AS
BEGIN
    SELECT SUM(Monto) FROM dbo.Movimiento WHERE IdUsuario = @IdUsuario AND TipoMovimiento = 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.InicioTotalGastos
    @IdUsuario int
AS
BEGIN
    SELECT SUM(Monto) FROM dbo.Movimiento WHERE IdUsuario = @IdUsuario AND TipoMovimiento = 0;
END;
GO

CREATE OR ALTER PROCEDURE dbo.InicioTotalAportes
    @IdUsuario int
AS
BEGIN
    SELECT SUM(mm.Monto) FROM dbo.MovimientoMeta mm INNER JOIN dbo.Meta m ON m.IdMeta = mm.IdMeta WHERE m.IdUsuario = @IdUsuario AND mm.TipoOperacion = 'Aporte';
END;
GO

CREATE OR ALTER PROCEDURE dbo.InicioTotalRetiros
    @IdUsuario int
AS
BEGIN
    SELECT SUM(mm.Monto) FROM dbo.MovimientoMeta mm INNER JOIN dbo.Meta m ON m.IdMeta = mm.IdMeta WHERE m.IdUsuario = @IdUsuario AND mm.TipoOperacion = 'Retiro';
END;
GO

CREATE OR ALTER PROCEDURE dbo.InicioListarMetas
    @IdUsuario int
AS
BEGIN
    SELECT m.IdMeta, m.NombreMeta AS Nombre, m.MontoObjetivo, m.EstadoMeta AS Estado, mm.TipoOperacion, mm.Monto AS MontoMovimiento FROM dbo.Meta m LEFT JOIN dbo.MovimientoMeta mm ON mm.IdMeta = m.IdMeta WHERE m.IdUsuario = @IdUsuario ORDER BY m.IdMeta, mm.IdMovimientoMeta;
END;
GO

CREATE OR ALTER PROCEDURE dbo.MetaProximosAportes
    @IdUsuario int,
    @Hoy date
AS
BEGIN
    SELECT ap.IdAporteProgramado, ap.IdMeta, m.NombreMeta, m.IconoMeta AS Icono, ap.FechaProgramada, ap.MontoProgramado FROM dbo.AporteProgramado ap INNER JOIN dbo.Meta m ON m.IdMeta = ap.IdMeta WHERE m.IdUsuario = @IdUsuario AND m.EstadoMeta = 'Activa' AND ap.FechaProgramada >= @Hoy ORDER BY ap.FechaProgramada, ap.IdAporteProgramado;
END;
GO

CREATE OR ALTER PROCEDURE dbo.CategoriaListarIngresos
    @IdUsuario int
AS
BEGIN
    SELECT IdCategoria, NombreCategoria, TipoCategoria FROM dbo.Categoria WHERE TipoCategoria = 'Ingreso' AND (IdUsuario IS NULL OR IdUsuario = @IdUsuario) ORDER BY NombreCategoria;
END;
GO

CREATE OR ALTER PROCEDURE dbo.CategoriaObtenerIngresoAutorizado
    @IdCategoria int,
    @IdUsuario int
AS
BEGIN
    SELECT IdCategoria, NombreCategoria, TipoCategoria FROM dbo.Categoria WHERE IdCategoria = @IdCategoria AND TipoCategoria = 'Ingreso' AND (IdUsuario IS NULL OR IdUsuario = @IdUsuario);
END;
GO

CREATE OR ALTER PROCEDURE dbo.MovimientoCrearIngreso
    @IdUsuario int,
    @IdCategoria int,
    @Monto decimal(18, 2),
    @FechaMovimiento datetime2(7),
    @Descripcion nvarchar(500) = NULL
AS
BEGIN
    INSERT INTO dbo.Movimiento (IdUsuario, IdCategoria, TipoMovimiento, Monto, Descripcion, FechaMovimiento) VALUES (@IdUsuario, @IdCategoria, 1, @Monto, @Descripcion, @FechaMovimiento);
END;
GO

CREATE OR ALTER PROCEDURE dbo.CategoriaListarGastos
    @IdUsuario int
AS
BEGIN
    SELECT IdCategoria, NombreCategoria, TipoCategoria FROM dbo.Categoria WHERE TipoCategoria = 'Gasto' AND (IdUsuario IS NULL OR IdUsuario = @IdUsuario) ORDER BY NombreCategoria;
END;
GO

CREATE OR ALTER PROCEDURE dbo.CategoriaObtenerGastoAutorizado
    @IdCategoria int,
    @IdUsuario int
AS
BEGIN
    SELECT IdCategoria, NombreCategoria, TipoCategoria FROM dbo.Categoria WHERE IdCategoria = @IdCategoria AND TipoCategoria = 'Gasto' AND (IdUsuario IS NULL OR IdUsuario = @IdUsuario);
END;
GO

CREATE OR ALTER PROCEDURE dbo.MovimientoCrearGasto
    @IdUsuario int,
    @IdCategoria int,
    @Monto decimal(18, 2),
    @FechaMovimiento datetime2(7),
    @Descripcion nvarchar(500) = NULL
AS
BEGIN
    INSERT INTO dbo.Movimiento (IdUsuario, IdCategoria, IdMovimientoFijo, TipoMovimiento, Monto, Descripcion, FechaMovimiento) VALUES (@IdUsuario, @IdCategoria, NULL, 0, @Monto, @Descripcion, @FechaMovimiento);
END;
GO

CREATE OR ALTER PROCEDURE dbo.MovimientoDetalleParaEliminar
    @IdMovimiento int,
    @IdUsuario int
AS
BEGIN
    SELECT m.IdMovimiento, m.IdUsuario, m.TipoMovimiento, m.Monto, m.Descripcion, c.NombreCategoria AS Categoria FROM dbo.Movimiento m LEFT JOIN dbo.Categoria c ON c.IdCategoria = m.IdCategoria WHERE m.IdMovimiento = @IdMovimiento AND m.IdUsuario = @IdUsuario;
END;
GO

CREATE OR ALTER PROCEDURE dbo.MovimientoEliminar
    @IdMovimiento int,
    @IdUsuario int
AS
BEGIN
    SELECT COUNT(*) FROM dbo.Movimiento WHERE IdMovimiento = @IdMovimiento AND IdUsuario = @IdUsuario;
    DELETE FROM dbo.Movimiento WHERE IdMovimiento = @IdMovimiento AND IdUsuario = @IdUsuario;
END;
GO

CREATE OR ALTER PROCEDURE dbo.DiagnosticoExisteTablaUsuario
AS
BEGIN
    SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'Usuario';
END;
GO

CREATE OR ALTER PROCEDURE dbo.MetaCrear
    @IdUsuario int,
    @NombreMeta nvarchar(100),
    @MontoObjetivo decimal(18,2),
    @FechaLimite date,
    @EstadoMeta nvarchar(20),
    @IconoMeta nvarchar(100)
AS
BEGIN
    INSERT INTO dbo.Meta (IdUsuario, NombreMeta, Descripcion, MontoObjetivo, FechaLimite, EstadoMeta, IconoMeta) VALUES (@IdUsuario, @NombreMeta, NULL, @MontoObjetivo, @FechaLimite, @EstadoMeta, @IconoMeta);
    SELECT MAX(IdMeta) FROM dbo.Meta WHERE IdUsuario = @IdUsuario;
END;
GO

CREATE OR ALTER PROCEDURE dbo.MetaRegistrarAporte
    @IdMeta int,
    @Monto decimal(18, 2),
    @TipoOperacion nvarchar(10)
AS
BEGIN
    INSERT INTO dbo.MovimientoMeta (IdMeta, Monto, TipoOperacion) VALUES (@IdMeta, @Monto, @TipoOperacion);
END;
GO

CREATE OR ALTER PROCEDURE dbo.CategoriaListarDisponibles
    @IdUsuario int
AS
BEGIN
    SELECT IdCategoria, NombreCategoria, TipoCategoria FROM dbo.Categoria WHERE IdUsuario IS NULL OR IdUsuario = @IdUsuario ORDER BY TipoCategoria, NombreCategoria;
END;
GO

CREATE OR ALTER PROCEDURE dbo.MovimientoIngresosDelPeriodo
    @IdUsuario int,
    @InicioMes datetime2(7),
    @FinMes datetime2(7)
AS
BEGIN
    SELECT SUM(Monto) FROM dbo.Movimiento WHERE IdUsuario = @IdUsuario AND TipoMovimiento = 1 AND FechaMovimiento >= @InicioMes AND FechaMovimiento < @FinMes;
END;
GO

CREATE OR ALTER PROCEDURE dbo.MovimientoGastosDelPeriodo
    @IdUsuario int,
    @InicioMes datetime2(7),
    @FinMes datetime2(7)
AS
BEGIN
    SELECT SUM(Monto) FROM dbo.Movimiento WHERE IdUsuario = @IdUsuario AND TipoMovimiento = 0 AND FechaMovimiento >= @InicioMes AND FechaMovimiento < @FinMes;
END;
GO

CREATE OR ALTER PROCEDURE dbo.MovimientoCategoriaPrincipal
    @IdUsuario int,
    @InicioMes datetime2(7),
    @FinMes datetime2(7)
AS
BEGIN
    SELECT c.IdCategoria, c.NombreCategoria, SUM(m.Monto) AS MontoTotal FROM dbo.Movimiento m INNER JOIN dbo.Categoria c ON c.IdCategoria = m.IdCategoria WHERE m.IdUsuario = @IdUsuario AND m.TipoMovimiento = 0 AND m.FechaMovimiento >= @InicioMes AND m.FechaMovimiento < @FinMes GROUP BY c.IdCategoria, c.NombreCategoria ORDER BY SUM(m.Monto) DESC, c.NombreCategoria;
END;
GO

CREATE OR ALTER PROCEDURE dbo.PresupuestoObtenerMensual
    @IdUsuario int,
    @Mes tinyint,
    @Anio smallint
AS
BEGIN
    SELECT IdPresupuesto, Mes, Anio, MontoLimite FROM dbo.PresupuestoGeneral WHERE IdUsuario = @IdUsuario AND Mes = @Mes AND Anio = @Anio ORDER BY FechaCreacion DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.MovimientoGastoPorCategoria
    @IdUsuario int,
    @InicioMes datetime2(7),
    @FinMes datetime2(7)
AS
BEGIN
    SELECT c.IdCategoria, c.NombreCategoria, SUM(m.Monto) AS MontoTotal FROM dbo.Categoria c INNER JOIN dbo.Movimiento m ON m.IdCategoria = c.IdCategoria WHERE (c.IdUsuario IS NULL OR c.IdUsuario = @IdUsuario) AND c.TipoCategoria = 'Gasto' AND m.IdUsuario = @IdUsuario AND m.TipoMovimiento = 0 AND m.FechaMovimiento >= @InicioMes AND m.FechaMovimiento < @FinMes GROUP BY c.IdCategoria, c.NombreCategoria HAVING SUM(m.Monto) > 0 ORDER BY SUM(m.Monto) DESC, c.NombreCategoria;
END;
GO

CREATE OR ALTER PROCEDURE dbo.InicioListarAportes
    @IdUsuario int
AS
BEGIN
    SELECT mm.IdMovimientoMeta AS IdMovimiento, m.IdUsuario, mm.TipoOperacion, mm.Monto, mm.FechaMovimientoMeta AS FechaMovimiento, m.NombreMeta AS Categoria, 'Meta' AS Origen FROM dbo.MovimientoMeta mm INNER JOIN dbo.Meta m ON m.IdMeta = mm.IdMeta WHERE m.IdUsuario = @IdUsuario ORDER BY mm.FechaMovimientoMeta DESC, mm.IdMovimientoMeta DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.HistorialListarMovimientos
    @IdUsuario int,
    @InicioMes datetime2(7),
    @FinMes datetime2(7)
AS
BEGIN
    SELECT m.IdMovimiento, m.FechaMovimiento, m.Descripcion, c.NombreCategoria AS Categoria, m.TipoMovimiento, m.IdCategoria, m.Monto, c.Icono AS IconoCategoria, 'Movimiento' AS Origen FROM dbo.Movimiento m LEFT JOIN dbo.Categoria c ON c.IdCategoria = m.IdCategoria WHERE m.IdUsuario = @IdUsuario AND m.FechaMovimiento >= @InicioMes AND m.FechaMovimiento < @FinMes ORDER BY m.FechaMovimiento DESC, m.IdMovimiento DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.HistorialListarMetas
    @IdUsuario int,
    @InicioMes datetime2(7),
    @FinMes datetime2(7)
AS
BEGIN
    SELECT mm.IdMovimientoMeta AS IdMovimiento, mm.FechaMovimientoMeta AS FechaMovimiento, mm.Monto, mm.TipoOperacion, meta.NombreMeta, 'Meta' AS Origen, 'meta' AS IconoCategoria FROM dbo.MovimientoMeta mm INNER JOIN dbo.Meta meta ON meta.IdMeta = mm.IdMeta WHERE meta.IdUsuario = @IdUsuario AND mm.FechaMovimientoMeta >= @InicioMes AND mm.FechaMovimientoMeta < @FinMes ORDER BY mm.FechaMovimientoMeta DESC, mm.IdMovimientoMeta DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.MetaListarDashboard
    @IdUsuario int
AS
BEGIN
    SELECT m.IdMeta, m.NombreMeta AS Nombre, m.Descripcion, m.MontoObjetivo, m.EstadoMeta AS Estado, m.IconoMeta AS Icono, mm.TipoOperacion, mm.Monto AS MontoMovimiento FROM dbo.Meta m LEFT JOIN dbo.MovimientoMeta mm ON mm.IdMeta = m.IdMeta WHERE m.IdUsuario = @IdUsuario ORDER BY m.IdMeta, mm.IdMovimientoMeta;
END;
GO

CREATE OR ALTER PROCEDURE dbo.MetaAporteMensual
    @IdUsuario int,
    @InicioMes datetime2(7),
    @FinMes datetime2(7)
AS
BEGIN
    SELECT SUM(mm.Monto) FROM dbo.MovimientoMeta mm INNER JOIN dbo.Meta m ON m.IdMeta = mm.IdMeta WHERE m.IdUsuario = @IdUsuario AND mm.TipoOperacion = 'Aporte' AND mm.FechaMovimientoMeta >= @InicioMes AND mm.FechaMovimientoMeta < @FinMes;
END;
GO
