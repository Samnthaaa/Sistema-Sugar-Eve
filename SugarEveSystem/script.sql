IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260317204532_AgregarInventarioGlobosBases'
)
BEGIN
    CREATE TABLE [Clientes] (
        [Id] int NOT NULL IDENTITY,
        [Nombre] nvarchar(100) NULL,
        [Telefono] nvarchar(20) NULL,
        [Email] nvarchar(100) NULL,
        CONSTRAINT [PK_Clientes] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260317204532_AgregarInventarioGlobosBases'
)
BEGIN
    CREATE TABLE [Inventario] (
        [Id] int NOT NULL IDENTITY,
        [Codigo] nvarchar(20) NULL,
        [Descripcion] nvarchar(200) NULL,
        [Tipo] nvarchar(50) NULL,
        [Cantidad] int NULL,
        [Foto] nvarchar(200) NULL,
        CONSTRAINT [PK_Inventario] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260317204532_AgregarInventarioGlobosBases'
)
BEGIN
    CREATE TABLE [Productos] (
        [id_producto] int NOT NULL IDENTITY,
        [tipo_producto] nvarchar(20) NOT NULL,
        [nombre] nvarchar(150) NOT NULL,
        [foto_url] nvarchar(255) NULL,
        CONSTRAINT [PK_Productos] PRIMARY KEY ([id_producto])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260317204532_AgregarInventarioGlobosBases'
)
BEGIN
    CREATE TABLE [Servicios] (
        [Id] int NOT NULL IDENTITY,
        [Nombre] nvarchar(100) NULL,
        [Descripcion] nvarchar(200) NULL,
        [Icono] nvarchar(100) NULL,
        CONSTRAINT [PK_Servicios] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260317204532_AgregarInventarioGlobosBases'
)
BEGIN
    CREATE TABLE [Usuarios] (
        [Id] int NOT NULL IDENTITY,
        [Nombre] nvarchar(100) NULL,
        [Password] nvarchar(200) NULL,
        [Rol] nvarchar(50) NULL,
        CONSTRAINT [PK_Usuarios] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260317204532_AgregarInventarioGlobosBases'
)
BEGIN
    CREATE TABLE [Inventario_Bases] (
        [id_inventario] int NOT NULL,
        [Material] nvarchar(50) NULL,
        [TipoForma] nvarchar(50) NULL,
        CONSTRAINT [PK_Inventario_Bases] PRIMARY KEY ([id_inventario]),
        CONSTRAINT [FK_Inventario_Bases_Inventario_id_inventario] FOREIGN KEY ([id_inventario]) REFERENCES [Inventario] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260317204532_AgregarInventarioGlobosBases'
)
BEGIN
    CREATE TABLE [Inventario_Globos] (
        [id_inventario] int NOT NULL,
        [Color] nvarchar(50) NULL,
        [Tamano] nvarchar(50) NULL,
        [Marca] nvarchar(50) NULL,
        CONSTRAINT [PK_Inventario_Globos] PRIMARY KEY ([id_inventario]),
        CONSTRAINT [FK_Inventario_Globos_Inventario_id_inventario] FOREIGN KEY ([id_inventario]) REFERENCES [Inventario] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260317204532_AgregarInventarioGlobosBases'
)
BEGIN
    CREATE TABLE [Bases_Seriales] (
        [unicodigo] nvarchar(50) NOT NULL,
        [id_producto] int NOT NULL,
        [estado] nvarchar(20) NULL,
        CONSTRAINT [PK_Bases_Seriales] PRIMARY KEY ([unicodigo]),
        CONSTRAINT [FK_Bases_Seriales_Productos_id_producto] FOREIGN KEY ([id_producto]) REFERENCES [Productos] ([id_producto]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260317204532_AgregarInventarioGlobosBases'
)
BEGIN
    CREATE TABLE [Producto_Bases] (
        [id_producto] int NOT NULL,
        [material] nvarchar(50) NULL,
        [tipo_base] nvarchar(50) NULL,
        CONSTRAINT [PK_Producto_Bases] PRIMARY KEY ([id_producto]),
        CONSTRAINT [FK_Producto_Bases_Productos_id_producto] FOREIGN KEY ([id_producto]) REFERENCES [Productos] ([id_producto]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260317204532_AgregarInventarioGlobosBases'
)
BEGIN
    CREATE TABLE [Producto_Globos] (
        [id_producto] int NOT NULL,
        [color] nvarchar(50) NULL,
        [tamano] nvarchar(50) NULL,
        [marca] nvarchar(50) NULL,
        CONSTRAINT [PK_Producto_Globos] PRIMARY KEY ([id_producto]),
        CONSTRAINT [FK_Producto_Globos_Productos_id_producto] FOREIGN KEY ([id_producto]) REFERENCES [Productos] ([id_producto]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260317204532_AgregarInventarioGlobosBases'
)
BEGIN
    CREATE TABLE [Checklists] (
        [Id] int NOT NULL IDENTITY,
        [ServicioId] int NULL,
        [Nombre] nvarchar(100) NULL,
        [Descripcion] nvarchar(200) NULL,
        [Categoria] nvarchar(100) NULL,
        CONSTRAINT [PK_Checklists] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Checklists_Servicios_ServicioId] FOREIGN KEY ([ServicioId]) REFERENCES [Servicios] ([Id]) ON DELETE SET NULL
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260317204532_AgregarInventarioGlobosBases'
)
BEGIN
    CREATE TABLE [Cotizaciones] (
        [Id] int NOT NULL IDENTITY,
        [NombreCliente] nvarchar(150) NOT NULL,
        [Evento] nvarchar(100) NULL,
        [ServicioId] int NULL,
        [FechaEvento] datetime2 NULL,
        [Monto] decimal(10,2) NULL,
        [Estado] nvarchar(50) NULL,
        [FechaCreacion] datetime2 NULL,
        CONSTRAINT [PK_Cotizaciones] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Cotizaciones_Servicios_ServicioId] FOREIGN KEY ([ServicioId]) REFERENCES [Servicios] ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260317204532_AgregarInventarioGlobosBases'
)
BEGIN
    CREATE TABLE [DetalleCotizacion] (
        [Id] int NOT NULL IDENTITY,
        [CotizacionId] int NULL,
        [ServicioId] int NULL,
        [Precio] decimal(10,2) NULL,
        CONSTRAINT [PK_DetalleCotizacion] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DetalleCotizacion_Cotizaciones_CotizacionId] FOREIGN KEY ([CotizacionId]) REFERENCES [Cotizaciones] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_DetalleCotizacion_Servicios_ServicioId] FOREIGN KEY ([ServicioId]) REFERENCES [Servicios] ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260317204532_AgregarInventarioGlobosBases'
)
BEGIN
    CREATE INDEX [IX_Bases_Seriales_id_producto] ON [Bases_Seriales] ([id_producto]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260317204532_AgregarInventarioGlobosBases'
)
BEGIN
    CREATE INDEX [IX_Checklists_ServicioId] ON [Checklists] ([ServicioId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260317204532_AgregarInventarioGlobosBases'
)
BEGIN
    CREATE INDEX [IX_Cotizaciones_ServicioId] ON [Cotizaciones] ([ServicioId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260317204532_AgregarInventarioGlobosBases'
)
BEGIN
    CREATE INDEX [IX_DetalleCotizacion_CotizacionId] ON [DetalleCotizacion] ([CotizacionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260317204532_AgregarInventarioGlobosBases'
)
BEGIN
    CREATE INDEX [IX_DetalleCotizacion_ServicioId] ON [DetalleCotizacion] ([ServicioId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260317204532_AgregarInventarioGlobosBases'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260317204532_AgregarInventarioGlobosBases', N'8.0.2');
END;
GO

COMMIT;
GO

