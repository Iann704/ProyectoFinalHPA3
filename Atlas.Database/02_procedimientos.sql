-- Procedimientos que usa la aplicacion. Ejecutar despues de 01_esquema.sql.
-- sqlcmd -S localhost -E -b -d ProyectoFinal -i sql\02_procedimientos.sql

USE ProyectoFinal;
GO

CREATE OR ALTER PROCEDURE dbo.usp_RegistrarUsuario
    @Nombre nvarchar(120),
    @Correo nvarchar(200),
    @PasswordHash nvarchar(200),
    @Telefono nvarchar(50),
    @Direccion nvarchar(300)
AS
BEGIN
    SET NOCOUNT ON;

    SET XACT_ABORT ON;
    BEGIN TRANSACTION;

    INSERT INTO dbo.Usuarios (Nombre, Correo, PasswordHash, Telefono, Direccion)
    VALUES (@Nombre, @Correo, @PasswordHash, @Telefono, @Direccion);

    IF @Direccion IS NOT NULL AND LTRIM(RTRIM(@Direccion)) <> N''
        INSERT INTO dbo.Ubicaciones (UsuarioId, Etiqueta, Direccion)
        VALUES (SCOPE_IDENTITY(), N'Principal', LTRIM(RTRIM(@Direccion)));

    COMMIT TRANSACTION;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_LoginUsuario
    @Correo nvarchar(200)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Nombre, Correo, PasswordHash, Telefono, Direccion, Rol
    FROM dbo.Usuarios
    WHERE Correo = @Correo;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_BuscarModelosActivos
    @Busqueda nvarchar(200) = NULL,
    @Orden nvarchar(20) = N'nombre',
    @UsuarioId int = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Orden = N'precio'
    BEGIN
        SELECT Id, Nombre, Descripcion, AnchoMm, AltoMm, ProfundoMm, Triangulos, Precio,
               CASE WHEN Imagen IS NULL THEN 0 ELSE 1 END AS TieneImagen
        FROM dbo.Modelos
        WHERE Activo = 1
          AND (@UsuarioId IS NULL OR UsuarioId = @UsuarioId)
          AND (@Busqueda IS NULL OR Nombre LIKE N'%' + @Busqueda + N'%'
               OR ISNULL(Descripcion, N'') LIKE N'%' + @Busqueda + N'%')
        ORDER BY Precio ASC, Nombre;
    END
    ELSE
    BEGIN
        SELECT Id, Nombre, Descripcion, AnchoMm, AltoMm, ProfundoMm, Triangulos, Precio,
               CASE WHEN Imagen IS NULL THEN 0 ELSE 1 END AS TieneImagen
        FROM dbo.Modelos
        WHERE Activo = 1
          AND (@UsuarioId IS NULL OR UsuarioId = @UsuarioId)
          AND (@Busqueda IS NULL OR Nombre LIKE N'%' + @Busqueda + N'%'
               OR ISNULL(Descripcion, N'') LIKE N'%' + @Busqueda + N'%')
        ORDER BY Nombre;
    END
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_ObtenerModelo
    @Id int,
    @SoloActivos bit
AS
BEGIN
    SET NOCOUNT ON;

    SELECT m.Id, m.Nombre, m.Descripcion, m.AnchoMm, m.AltoMm, m.ProfundoMm, m.Triangulos, m.Precio,
           CASE WHEN m.Imagen IS NULL THEN 0 ELSE 1 END AS TieneImagen,
           u.Nombre AS PublicadoPor
    FROM dbo.Modelos m
    LEFT JOIN dbo.Usuarios u ON u.Id = m.UsuarioId
    WHERE m.Id = @Id
      AND (@SoloActivos = 0 OR m.Activo = 1);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_ObtenerImagenModelo
    @Id int,
    @UsuarioId int = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Imagen
    FROM dbo.Modelos
    WHERE Id = @Id
      AND (@UsuarioId IS NULL OR UsuarioId = @UsuarioId);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_AgregarModelo
    @Nombre nvarchar(120),
    @Descripcion nvarchar(500),
    @ArchivoStl varbinary(max),
    @Imagen varbinary(max),
    @AnchoMm decimal(18, 2),
    @AltoMm decimal(18, 2),
    @ProfundoMm decimal(18, 2),
    @Triangulos int,
    @Precio decimal(18, 2),
    @UsuarioId int
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Modelos (Nombre, Descripcion, ArchivoStl, Imagen, AnchoMm, AltoMm, ProfundoMm, Triangulos, Precio, UsuarioId)
    OUTPUT INSERTED.Id
    VALUES (@Nombre, @Descripcion, @ArchivoStl, @Imagen, @AnchoMm, @AltoMm, @ProfundoMm, @Triangulos, @Precio, @UsuarioId);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_ObtenerStlModelo
    @Id int,
    @UsuarioId int = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ArchivoStl
    FROM dbo.Modelos
    WHERE Id = @Id
      AND (@UsuarioId IS NULL OR UsuarioId = @UsuarioId);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_GuardarImagenModelo
    @Id int,
    @Imagen varbinary(max)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Modelos
    SET Imagen = @Imagen
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_ListarModelosAdmin
    @UsuarioId int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Nombre, Descripcion, AnchoMm, AltoMm, ProfundoMm, Triangulos, Precio, Activo
    FROM dbo.Modelos
    WHERE UsuarioId = @UsuarioId
    ORDER BY Nombre;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_ActualizarModelo
    @Id int,
    @UsuarioId int,
    @Nombre nvarchar(120),
    @Descripcion nvarchar(500),
    @Precio decimal(18, 2),
    @Activo bit
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Modelos
    SET Nombre = @Nombre, Descripcion = @Descripcion, Precio = @Precio, Activo = @Activo
    WHERE Id = @Id AND UsuarioId = @UsuarioId;

    SELECT @@ROWCOUNT;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_AgregarAlCarrito
    @UsuarioId int,
    @ModeloId int,
    @Cantidad int
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.CarritoItems
    SET Cantidad = Cantidad + @Cantidad
    WHERE UsuarioId = @UsuarioId AND ModeloId = @ModeloId;

    IF @@ROWCOUNT = 0
        INSERT INTO dbo.CarritoItems (UsuarioId, ModeloId, Cantidad)
        VALUES (@UsuarioId, @ModeloId, @Cantidad);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_ObtenerCarrito
    @UsuarioId int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT c.ModeloId, m.Nombre, m.Precio, c.Cantidad, c.ColorImpresion
    FROM dbo.CarritoItems c
    INNER JOIN dbo.Modelos m ON m.Id = c.ModeloId
    WHERE c.UsuarioId = @UsuarioId
    ORDER BY m.Nombre;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_CambiarCantidadCarrito
    @UsuarioId int,
    @ModeloId int,
    @Cantidad int
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.CarritoItems
    SET Cantidad = @Cantidad
    WHERE UsuarioId = @UsuarioId AND ModeloId = @ModeloId;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_QuitarDelCarrito
    @UsuarioId int,
    @ModeloId int
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.CarritoItems
    WHERE UsuarioId = @UsuarioId AND ModeloId = @ModeloId;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_CrearPedido
    @UsuarioId int,
    @Direccion nvarchar(300),
    @Notas nvarchar(500)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @Items TABLE
    (
        ModeloId int NOT NULL,
        Cantidad int NOT NULL,
        Precio decimal(18, 2) NOT NULL,
        Color nvarchar(7) NULL
    );

    INSERT INTO @Items (ModeloId, Cantidad, Precio, Color)
    SELECT c.ModeloId, c.Cantidad, m.Precio, c.ColorImpresion
    FROM dbo.CarritoItems c WITH (UPDLOCK, HOLDLOCK)
    INNER JOIN dbo.Modelos m ON m.Id = c.ModeloId
    WHERE c.UsuarioId = @UsuarioId;

    IF NOT EXISTS (SELECT 1 FROM @Items)
    BEGIN
        ROLLBACK TRANSACTION;
        SELECT CAST(0 AS int);
        RETURN;
    END

    DECLARE @Total decimal(18, 2) = (SELECT SUM(Cantidad * Precio) FROM @Items);
    DECLARE @Nuevo TABLE (Id int NOT NULL);

    INSERT INTO dbo.Pedidos (UsuarioId, DireccionEntrega, Notas, Total)
    OUTPUT INSERTED.Id INTO @Nuevo (Id)
    VALUES (@UsuarioId, @Direccion, @Notas, @Total);

    DECLARE @PedidoId int = (SELECT Id FROM @Nuevo);

    INSERT INTO dbo.DetallePedido (PedidoId, ModeloId, Cantidad, PrecioUnitario, ColorImpresion)
    SELECT @PedidoId, ModeloId, Cantidad, Precio, ISNULL(Color, N'#314595')
    FROM @Items;

    DELETE FROM dbo.CarritoItems
    WHERE UsuarioId = @UsuarioId;

    COMMIT TRANSACTION;
    SELECT @PedidoId;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_ListarPedidos
    @Estado nvarchar(30) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT p.Id, p.Fecha, u.Nombre, u.Correo, u.Telefono,
           p.DireccionEntrega, p.Estado, p.Total, p.Notas
    FROM dbo.Pedidos p
    INNER JOIN dbo.Usuarios u ON u.Id = p.UsuarioId
    WHERE (@Estado IS NULL OR p.Estado = @Estado)
    ORDER BY p.Fecha DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_ListarPedidosUsuario
    @UsuarioId int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT p.Id, p.Fecha, u.Nombre, u.Correo, u.Telefono,
           p.DireccionEntrega, p.Estado, p.Total, p.Notas
    FROM dbo.Pedidos p
    INNER JOIN dbo.Usuarios u ON u.Id = p.UsuarioId
    WHERE p.UsuarioId = @UsuarioId
    ORDER BY p.Fecha DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_ObtenerDetallePedido
    @PedidoId int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT d.ModeloId, m.Nombre, d.Cantidad, d.PrecioUnitario, d.ColorImpresion
    FROM dbo.DetallePedido d
    INNER JOIN dbo.Modelos m ON m.Id = d.ModeloId
    WHERE d.PedidoId = @PedidoId
    ORDER BY m.Nombre;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_GuardarColorCarrito
    @UsuarioId int,
    @ModeloId int,
    @Color nvarchar(7)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.CarritoItems
    SET ColorImpresion = @Color
    WHERE UsuarioId = @UsuarioId AND ModeloId = @ModeloId;
END
GO

DROP PROCEDURE IF EXISTS dbo.usp_GuardarColorDetalle;
GO

CREATE OR ALTER PROCEDURE dbo.usp_CambiarEstadoPedido
    @PedidoId int,
    @Estado nvarchar(30)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Pedidos
    SET Estado = @Estado
    WHERE Id = @PedidoId;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_ObtenerUsuario
    @Id int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Nombre, Correo, Telefono, Direccion, Rol
    FROM dbo.Usuarios
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_ActualizarPerfil
    @Id int,
    @Nombre nvarchar(120),
    @Telefono nvarchar(50)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Usuarios
    SET Nombre = @Nombre, Telefono = @Telefono
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_ListarUbicaciones
    @UsuarioId int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Etiqueta, Direccion
    FROM dbo.Ubicaciones
    WHERE UsuarioId = @UsuarioId
    ORDER BY Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_AgregarUbicacion
    @UsuarioId int,
    @Etiqueta nvarchar(60),
    @Direccion nvarchar(300)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Ubicaciones (UsuarioId, Etiqueta, Direccion)
    VALUES (@UsuarioId, @Etiqueta, @Direccion);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_ActualizarUbicacion
    @Id int,
    @UsuarioId int,
    @Etiqueta nvarchar(60),
    @Direccion nvarchar(300)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Ubicaciones
    SET Etiqueta = @Etiqueta, Direccion = @Direccion
    WHERE Id = @Id AND UsuarioId = @UsuarioId;

    SELECT @@ROWCOUNT;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_EliminarUbicacion
    @Id int,
    @UsuarioId int
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.Ubicaciones
    WHERE Id = @Id AND UsuarioId = @UsuarioId;

    SELECT @@ROWCOUNT;
END
GO

DROP PROCEDURE IF EXISTS dbo.usp_ListarModelosActivos;
DROP PROCEDURE IF EXISTS dbo.usp_PedidoPerteneceAUsuario;
GO
