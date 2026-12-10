-- Login de la aplicacion. Solo puede ejecutar procedimientos.
-- Las tablas siguen siendo de dbo: el procedimiento entra por encadenamiento de propiedad.
-- sqlcmd -S localhost -E -b -i sql\03_usuario.sql
--
-- Login: atlas_app
-- Clave: Atlas.app#2026

USE master;
GO

IF NOT EXISTS (SELECT 1 FROM sys.sql_logins WHERE name = N'atlas_app')
    CREATE LOGIN atlas_app
        WITH PASSWORD = N'Atlas.app#2026',
             CHECK_POLICY = ON,
             CHECK_EXPIRATION = OFF,
             DEFAULT_DATABASE = ProyectoFinal;
ELSE
    ALTER LOGIN atlas_app
        WITH PASSWORD = N'Atlas.app#2026',
             CHECK_POLICY = ON,
             CHECK_EXPIRATION = OFF,
             DEFAULT_DATABASE = ProyectoFinal;
GO

USE ProyectoFinal;
GO

IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'atlas_app')
    CREATE USER atlas_app FOR LOGIN atlas_app;
GO

IF IS_ROLEMEMBER(N'db_owner', N'atlas_app') = 1
    ALTER ROLE db_owner DROP MEMBER atlas_app;
IF IS_ROLEMEMBER(N'db_datareader', N'atlas_app') = 1
    ALTER ROLE db_datareader DROP MEMBER atlas_app;
IF IS_ROLEMEMBER(N'db_datawriter', N'atlas_app') = 1
    ALTER ROLE db_datawriter DROP MEMBER atlas_app;
IF IS_ROLEMEMBER(N'db_ddladmin', N'atlas_app') = 1
    ALTER ROLE db_ddladmin DROP MEMBER atlas_app;
GO

GRANT EXECUTE ON dbo.usp_RegistrarUsuario TO atlas_app;
GRANT EXECUTE ON dbo.usp_LoginUsuario TO atlas_app;
GRANT EXECUTE ON dbo.usp_BuscarModelosActivos TO atlas_app;
GRANT EXECUTE ON dbo.usp_ObtenerModelo TO atlas_app;
GRANT EXECUTE ON dbo.usp_ObtenerImagenModelo TO atlas_app;
GRANT EXECUTE ON dbo.usp_AgregarModelo TO atlas_app;
GRANT EXECUTE ON dbo.usp_ObtenerStlModelo TO atlas_app;
GRANT EXECUTE ON dbo.usp_GuardarImagenModelo TO atlas_app;
GRANT EXECUTE ON dbo.usp_ListarModelosAdmin TO atlas_app;
GRANT EXECUTE ON dbo.usp_ActualizarModelo TO atlas_app;
GRANT EXECUTE ON dbo.usp_AgregarAlCarrito TO atlas_app;
GRANT EXECUTE ON dbo.usp_ObtenerCarrito TO atlas_app;
GRANT EXECUTE ON dbo.usp_CambiarCantidadCarrito TO atlas_app;
GRANT EXECUTE ON dbo.usp_QuitarDelCarrito TO atlas_app;
GRANT EXECUTE ON dbo.usp_CrearPedido TO atlas_app;
GRANT EXECUTE ON dbo.usp_ListarPedidos TO atlas_app;
GRANT EXECUTE ON dbo.usp_ListarPedidosUsuario TO atlas_app;
GRANT EXECUTE ON dbo.usp_ObtenerDetallePedido TO atlas_app;
GRANT EXECUTE ON dbo.usp_CambiarEstadoPedido TO atlas_app;
GRANT EXECUTE ON dbo.usp_GuardarColorCarrito TO atlas_app;
GRANT EXECUTE ON dbo.usp_ObtenerUsuario TO atlas_app;
GRANT EXECUTE ON dbo.usp_ActualizarPerfil TO atlas_app;
GRANT EXECUTE ON dbo.usp_ListarUbicaciones TO atlas_app;
GRANT EXECUTE ON dbo.usp_AgregarUbicacion TO atlas_app;
GRANT EXECUTE ON dbo.usp_ActualizarUbicacion TO atlas_app;
GRANT EXECUTE ON dbo.usp_EliminarUbicacion TO atlas_app;
GO

DECLARE @Procedimientos int = (
    SELECT COUNT(*)
    FROM sys.procedures
    WHERE schema_id = SCHEMA_ID(N'dbo')
      AND name IN (
          N'usp_RegistrarUsuario', N'usp_LoginUsuario',
          N'usp_BuscarModelosActivos', N'usp_ObtenerModelo', N'usp_ObtenerImagenModelo',
          N'usp_AgregarModelo', N'usp_ObtenerStlModelo', N'usp_GuardarImagenModelo',
          N'usp_ListarModelosAdmin', N'usp_ActualizarModelo', N'usp_AgregarAlCarrito',
          N'usp_ObtenerCarrito', N'usp_CambiarCantidadCarrito', N'usp_QuitarDelCarrito',
          N'usp_CrearPedido', N'usp_ListarPedidos', N'usp_ListarPedidosUsuario',
          N'usp_ObtenerDetallePedido', N'usp_CambiarEstadoPedido',
          N'usp_GuardarColorCarrito', N'usp_ObtenerUsuario', N'usp_ActualizarPerfil',
          N'usp_ListarUbicaciones', N'usp_AgregarUbicacion', N'usp_ActualizarUbicacion',
          N'usp_EliminarUbicacion')
);

IF @Procedimientos <> 26
    THROW 50001, 'Faltan procedimientos. Ejecuta 02_procedimientos.sql.', 1;

DECLARE @Ejecuta int = (
    SELECT COUNT(*)
    FROM sys.database_permissions
    WHERE grantee_principal_id = DATABASE_PRINCIPAL_ID(N'atlas_app')
      AND permission_name = N'EXECUTE'
      AND state = N'G'
);

IF @Ejecuta <> 26
    THROW 50002, 'atlas_app no tiene EXECUTE sobre los 26 procedimientos.', 1;

IF EXISTS (
    SELECT 1
    FROM sys.database_permissions
    WHERE grantee_principal_id = DATABASE_PRINCIPAL_ID(N'atlas_app')
      AND permission_name IN (N'SELECT', N'INSERT', N'UPDATE', N'DELETE', N'ALTER', N'CONTROL')
)
    THROW 50003, 'atlas_app tiene permisos directos sobre objetos.', 1;
GO
