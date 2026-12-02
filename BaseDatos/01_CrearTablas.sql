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
CREATE TABLE [dbo].[Prestatarios] (
    [Id] int NOT NULL IDENTITY,
    [Nombre] nvarchar(100) NOT NULL,
    [NumeroControl] nvarchar(30) NOT NULL,
    [Activo] bit NOT NULL,
    CONSTRAINT [PK_Prestatarios] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_Prestatarios_Control] CHECK (LEN(LTRIM(RTRIM([NumeroControl]))) > 0),
    CONSTRAINT [CK_Prestatarios_Nombre] CHECK (LEN(LTRIM(RTRIM([Nombre]))) > 0)
);

CREATE TABLE [dbo].[TiposEquipo] (
    [Id] int NOT NULL IDENTITY,
    [Nombre] nvarchar(100) NOT NULL,
    [Familia] int NOT NULL,
    [Descripcion] nvarchar(500) NOT NULL,
    [Activo] bit NOT NULL,
    CONSTRAINT [PK_TiposEquipo] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_TiposEquipo_Familia] CHECK ([Familia] IN (0, 1, 2, 3)),
    CONSTRAINT [CK_TiposEquipo_Nombre] CHECK (LEN(LTRIM(RTRIM([Nombre]))) > 0)
);

CREATE TABLE [dbo].[UsuariosSistema] (
    [Id] int NOT NULL IDENTITY,
    [Nombre] nvarchar(100) NOT NULL,
    [NombreUsuario] nvarchar(50) NOT NULL,
    [PasswordHash] nvarchar(512) NOT NULL,
    [Rol] nvarchar(20) NOT NULL,
    [Activo] bit NOT NULL,
    CONSTRAINT [PK_UsuariosSistema] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_Usuarios_Cuenta] CHECK (LEN(LTRIM(RTRIM([NombreUsuario]))) > 0),
    CONSTRAINT [CK_Usuarios_Hash] CHECK (LEN([PasswordHash]) > 0),
    CONSTRAINT [CK_Usuarios_Nombre] CHECK (LEN(LTRIM(RTRIM([Nombre]))) > 0),
    CONSTRAINT [CK_Usuarios_Rol] CHECK ([Rol] IN (N'Administrador', N'Operador'))
);

CREATE TABLE [dbo].[Equipos] (
    [Id] int NOT NULL IDENTITY,
    [TipoEquipoId] int NOT NULL,
    [Nombre] nvarchar(100) NOT NULL,
    [NumeroSerie] nvarchar(100) NOT NULL,
    [Estado] int NOT NULL,
    [RamGB] int NULL,
    [AlmacenamientoGB] int NULL,
    [Almacenamiento] int NULL,
    [BateriaFunciona] bit NULL,
    [IncluyePerifericos] bit NULL,
    [ModeloPlaca] nvarchar(100) NULL,
    [Observaciones] nvarchar(500) NOT NULL,
    CONSTRAINT [PK_Equipos] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_Equipos_Almacenamiento] CHECK ([Almacenamiento] IS NULL OR [Almacenamiento] IN (0, 1, 2)),
    CONSTRAINT [CK_Equipos_Capacidad] CHECK ([AlmacenamientoGB] IS NULL OR [AlmacenamientoGB] > 0),
    CONSTRAINT [CK_Equipos_Estado] CHECK ([Estado] IN (0, 1, 2, 3)),
    CONSTRAINT [CK_Equipos_Nombre] CHECK (LEN(LTRIM(RTRIM([Nombre]))) > 0),
    CONSTRAINT [CK_Equipos_Ram] CHECK ([RamGB] IS NULL OR [RamGB] > 0),
    CONSTRAINT [FK_Equipos_TiposEquipo_TipoEquipoId] FOREIGN KEY ([TipoEquipoId]) REFERENCES [dbo].[TiposEquipo] ([Id])
);

CREATE TABLE [dbo].[ComponentesEquipo] (
    [Id] int NOT NULL IDENTITY,
    [EquipoId] int NOT NULL,
    [Nombre] nvarchar(100) NOT NULL,
    [Modelo] nvarchar(100) NOT NULL,
    [CantidadEsperada] int NOT NULL,
    [Obligatorio] bit NOT NULL,
    CONSTRAINT [PK_ComponentesEquipo] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_Componentes_Cantidad] CHECK ([CantidadEsperada] > 0),
    CONSTRAINT [CK_Componentes_Nombre] CHECK (LEN(LTRIM(RTRIM([Nombre]))) > 0),
    CONSTRAINT [FK_ComponentesEquipo_Equipos_EquipoId] FOREIGN KEY ([EquipoId]) REFERENCES [dbo].[Equipos] ([Id])
);

CREATE TABLE [dbo].[Prestamos] (
    [Id] int NOT NULL IDENTITY,
    [EquipoId] int NOT NULL,
    [PrestatarioId] int NOT NULL,
    [UsuarioEntregaId] int NOT NULL,
    [UsuarioRecepcionId] int NULL,
    [FechaPrestamo] datetimeoffset NOT NULL,
    [FechaLimite] datetimeoffset NOT NULL,
    [FechaDevolucion] datetimeoffset NULL,
    [ObservacionesEntrega] nvarchar(500) NOT NULL,
    [ObservacionesDevolucion] nvarchar(500) NOT NULL,
    [DanadoAlDevolver] bit NOT NULL,
    CONSTRAINT [PK_Prestamos] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_Prestamos_Dano] CHECK ([DanadoAlDevolver] = 0 OR [FechaDevolucion] IS NOT NULL),
    CONSTRAINT [CK_Prestamos_Fechas] CHECK ([FechaLimite] > [FechaPrestamo] AND ([FechaDevolucion] IS NULL OR [FechaDevolucion] >= [FechaPrestamo])),
    CONSTRAINT [CK_Prestamos_Recepcion] CHECK (([FechaDevolucion] IS NULL AND [UsuarioRecepcionId] IS NULL) OR ([FechaDevolucion] IS NOT NULL AND [UsuarioRecepcionId] IS NOT NULL)),
    CONSTRAINT [FK_Prestamos_Equipos_EquipoId] FOREIGN KEY ([EquipoId]) REFERENCES [dbo].[Equipos] ([Id]),
    CONSTRAINT [FK_Prestamos_Prestatarios_PrestatarioId] FOREIGN KEY ([PrestatarioId]) REFERENCES [dbo].[Prestatarios] ([Id]),
    CONSTRAINT [FK_Prestamos_UsuariosSistema_UsuarioEntregaId] FOREIGN KEY ([UsuarioEntregaId]) REFERENCES [dbo].[UsuariosSistema] ([Id]),
    CONSTRAINT [FK_Prestamos_UsuariosSistema_UsuarioRecepcionId] FOREIGN KEY ([UsuarioRecepcionId]) REFERENCES [dbo].[UsuariosSistema] ([Id])
);

CREATE TABLE [dbo].[DetallesPrestamo] (
    [Id] int NOT NULL IDENTITY,
    [PrestamoId] int NOT NULL,
    [ComponenteId] int NOT NULL,
    [NombreComponente] nvarchar(100) NOT NULL,
    [Modelo] nvarchar(100) NOT NULL,
    [CantidadEntregada] int NOT NULL,
    [CantidadDevuelta] int NULL,
    CONSTRAINT [PK_DetallesPrestamo] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_Detalles_Devolucion] CHECK ([CantidadDevuelta] IS NULL OR ([CantidadDevuelta] >= 0 AND [CantidadDevuelta] <= [CantidadEntregada])),
    CONSTRAINT [CK_Detalles_Entrega] CHECK ([CantidadEntregada] >= 0),
    CONSTRAINT [CK_Detalles_Nombre] CHECK (LEN(LTRIM(RTRIM([NombreComponente]))) > 0),
    CONSTRAINT [FK_DetallesPrestamo_ComponentesEquipo_ComponenteId] FOREIGN KEY ([ComponenteId]) REFERENCES [dbo].[ComponentesEquipo] ([Id]),
    CONSTRAINT [FK_DetallesPrestamo_Prestamos_PrestamoId] FOREIGN KEY ([PrestamoId]) REFERENCES [dbo].[Prestamos] ([Id])
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Descripcion', N'Familia', N'Nombre') AND [object_id] = OBJECT_ID(N'[dbo].[TiposEquipo]'))
    SET IDENTITY_INSERT [dbo].[TiposEquipo] ON;
INSERT INTO [dbo].[TiposEquipo] ([Id], [Activo], [Descripcion], [Familia], [Nombre])
VALUES (1, CAST(1 AS bit), N'', 1, N'Laptop'),
(2, CAST(1 AS bit), N'', 2, N'Computadora de escritorio'),
(3, CAST(1 AS bit), N'', 3, N'Kit de electrónica'),
(4, CAST(1 AS bit), N'', 0, N'Proyector');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Activo', N'Descripcion', N'Familia', N'Nombre') AND [object_id] = OBJECT_ID(N'[dbo].[TiposEquipo]'))
    SET IDENTITY_INSERT [dbo].[TiposEquipo] OFF;

CREATE INDEX [IX_ComponentesEquipo_EquipoId] ON [dbo].[ComponentesEquipo] ([EquipoId]);

CREATE INDEX [IX_DetallesPrestamo_ComponenteId] ON [dbo].[DetallesPrestamo] ([ComponenteId]);

CREATE UNIQUE INDEX [IX_DetallesPrestamo_PrestamoId_ComponenteId] ON [dbo].[DetallesPrestamo] ([PrestamoId], [ComponenteId]);

CREATE UNIQUE INDEX [IX_Equipos_NumeroSerie] ON [dbo].[Equipos] ([NumeroSerie]) WHERE [NumeroSerie] <> N'';

CREATE INDEX [IX_Equipos_TipoEquipoId] ON [dbo].[Equipos] ([TipoEquipoId]);

CREATE UNIQUE INDEX [IX_Prestamos_EquipoId] ON [dbo].[Prestamos] ([EquipoId]) WHERE [FechaDevolucion] IS NULL;

CREATE INDEX [IX_Prestamos_PrestatarioId] ON [dbo].[Prestamos] ([PrestatarioId]);

CREATE INDEX [IX_Prestamos_UsuarioEntregaId] ON [dbo].[Prestamos] ([UsuarioEntregaId]);

CREATE INDEX [IX_Prestamos_UsuarioRecepcionId] ON [dbo].[Prestamos] ([UsuarioRecepcionId]);

CREATE UNIQUE INDEX [IX_Prestatarios_NumeroControl] ON [dbo].[Prestatarios] ([NumeroControl]);

CREATE UNIQUE INDEX [IX_TiposEquipo_Nombre] ON [dbo].[TiposEquipo] ([Nombre]);

CREATE UNIQUE INDEX [IX_UsuariosSistema_NombreUsuario] ON [dbo].[UsuariosSistema] ([NombreUsuario]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261201182425_CrearBaseInicial', N'11.0.0');

COMMIT;
GO
