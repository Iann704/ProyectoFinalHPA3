-- ProyectoFinal (SQL Server). Ejecutar como administrador de la instancia.
-- sqlcmd -S localhost -E -C -b -i sql\01_esquema.sql
--
-- Si las tablas ya existen, este script no las modifica.
-- Cuenta de la aplicacion (rol Admin), no es el login de SQL:
--   admin@atlas.local / Admin#2026

IF DB_ID(N'ProyectoFinal') IS NULL
    CREATE DATABASE ProyectoFinal;
GO

USE ProyectoFinal;
GO

IF OBJECT_ID(N'dbo.Usuarios', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Usuarios
    (
        Id int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Usuarios PRIMARY KEY,
        Nombre nvarchar(120) NOT NULL,
        Correo nvarchar(200) NOT NULL,
        PasswordHash nvarchar(200) NOT NULL,
        Telefono nvarchar(50) NULL,
        Direccion nvarchar(300) NULL,
        Rol nvarchar(20) NOT NULL CONSTRAINT DF_Usuarios_Rol DEFAULT (N'Cliente'),
        CONSTRAINT UQ_Usuarios_Correo UNIQUE (Correo)
    );
END
GO

IF OBJECT_ID(N'dbo.Modelos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Modelos
    (
        Id int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Modelos PRIMARY KEY,
        Nombre nvarchar(120) NOT NULL,
        Descripcion nvarchar(500) NULL,
        ArchivoStl varbinary(max) NOT NULL,
        Imagen varbinary(max) NULL,
        AnchoMm decimal(18, 2) NULL,
        AltoMm decimal(18, 2) NULL,
        ProfundoMm decimal(18, 2) NULL,
        Triangulos int NULL,
        Precio decimal(18, 2) NOT NULL,
        Activo bit NOT NULL CONSTRAINT DF_Modelos_Activo DEFAULT (1),
        UsuarioId int NULL,
        CONSTRAINT FK_Modelos_Usuario FOREIGN KEY (UsuarioId) REFERENCES dbo.Usuarios (Id)
    );
END
GO

IF OBJECT_ID(N'dbo.Pedidos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Pedidos
    (
        Id int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Pedidos PRIMARY KEY,
        UsuarioId int NOT NULL,
        Fecha datetime NOT NULL CONSTRAINT DF_Pedidos_Fecha DEFAULT (GETDATE()),
        DireccionEntrega nvarchar(300) NULL,
        Notas nvarchar(500) NULL,
        Estado nvarchar(30) NOT NULL CONSTRAINT DF_Pedidos_Estado DEFAULT (N'Pendiente'),
        Total decimal(18, 2) NOT NULL,
        CONSTRAINT FK_Pedidos_Usuario FOREIGN KEY (UsuarioId) REFERENCES dbo.Usuarios (Id),
        CONSTRAINT CK_Pedidos_Estado CHECK (
            Estado = N'Pendiente' OR Estado = N'En impresion' OR Estado = N'Listo'
            OR Estado = N'Entregado' OR Estado = N'Cancelado')
    );
END
GO

IF OBJECT_ID(N'dbo.DetallePedido', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DetallePedido
    (
        PedidoId int NOT NULL,
        ModeloId int NOT NULL,
        Cantidad int NOT NULL,
        PrecioUnitario decimal(18, 2) NOT NULL,
        CONSTRAINT PK_DetallePedido PRIMARY KEY (PedidoId, ModeloId),
        CONSTRAINT FK_Detalle_Pedido FOREIGN KEY (PedidoId) REFERENCES dbo.Pedidos (Id),
        CONSTRAINT FK_Detalle_Modelo FOREIGN KEY (ModeloId) REFERENCES dbo.Modelos (Id)
    );
END
GO

IF COL_LENGTH(N'dbo.DetallePedido', N'ColorImpresion') IS NULL
    ALTER TABLE dbo.DetallePedido ADD ColorImpresion nvarchar(7) NULL;
GO

IF OBJECT_ID(N'dbo.CarritoItems', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CarritoItems
    (
        UsuarioId int NOT NULL,
        ModeloId int NOT NULL,
        Cantidad int NOT NULL,
        CONSTRAINT PK_CarritoItems PRIMARY KEY (UsuarioId, ModeloId),
        CONSTRAINT FK_Carrito_Usuario FOREIGN KEY (UsuarioId) REFERENCES dbo.Usuarios (Id),
        CONSTRAINT FK_Carrito_Modelo FOREIGN KEY (ModeloId) REFERENCES dbo.Modelos (Id)
    );
END
GO

IF COL_LENGTH(N'dbo.CarritoItems', N'ColorImpresion') IS NULL
    ALTER TABLE dbo.CarritoItems ADD ColorImpresion nvarchar(7) NULL;
GO

IF OBJECT_ID(N'dbo.Ubicaciones', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Ubicaciones
    (
        Id int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Ubicaciones PRIMARY KEY,
        UsuarioId int NOT NULL,
        Etiqueta nvarchar(60) NOT NULL,
        Direccion nvarchar(300) NOT NULL,
        CONSTRAINT FK_Ubicaciones_Usuario FOREIGN KEY (UsuarioId) REFERENCES dbo.Usuarios (Id)
    );
END
GO

INSERT INTO dbo.Ubicaciones (UsuarioId, Etiqueta, Direccion)
SELECT u.Id, N'Principal', LTRIM(RTRIM(u.Direccion))
FROM dbo.Usuarios u
WHERE u.Direccion IS NOT NULL
  AND LTRIM(RTRIM(u.Direccion)) <> N''
  AND NOT EXISTS (SELECT 1 FROM dbo.Ubicaciones x WHERE x.UsuarioId = u.Id);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE Correo = N'admin@atlas.local')
BEGIN
    INSERT INTO dbo.Usuarios (Nombre, Correo, PasswordHash, Rol)
    VALUES (
        N'Administrador',
        N'admin@atlas.local',
        N'$2a$11$fW9TLh2337VGWc0n5vTHf.snI9bF4tEDDl1.J5s9ubpBT5izRMeqW',
        N'Admin');
END
GO
