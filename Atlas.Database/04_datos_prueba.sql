-- Semilla: administradores de impresoras y sus modelos.
-- Ejecutar como administrador de la instancia, despues de 01, 02 y 03.
-- recrear.ps1 pasa la carpeta de STL; si se corre este archivo solo, usa la ruta de abajo.
--
-- Los cuatro entran con la misma clave: Impresora#2026
--   ana.rios@atlas.local      Taller Ortesis
--   diego.mora@atlas.local    Taller Candelabro
--   lucia.pardo@atlas.local   Taller Ciudad
--   sofia.leon@atlas.local    Taller Soportes
--
-- No se cargan los STL de mas de 15 MB (el visor y el limite de subida no los aguantan bien):
--   Luxor500_solido.stl
--   OrtesisTest1model.stl
--   ortesis-a9c4780d.stl
--   lugia_superandom1_.stl (1).stl
--   lugia_superandom1_.stl.stl

:setvar Dir "D:\PROYECTOS\ProyectoFinalHPA3\Atlas.Resources\STL Examples"

USE ProyectoFinal;
GO

IF COL_LENGTH(N'dbo.Modelos', N'UsuarioId') IS NULL
    ALTER TABLE dbo.Modelos ADD UsuarioId int NULL;
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.foreign_keys
    WHERE name = N'FK_Modelos_Usuario'
)
    ALTER TABLE dbo.Modelos
        ADD CONSTRAINT FK_Modelos_Usuario
        FOREIGN KEY (UsuarioId) REFERENCES dbo.Usuarios (Id);
GO

DECLARE @Dir nvarchar(400) = N'$(Dir)';

DECLARE @Admins TABLE (
    Nombre nvarchar(120) NOT NULL,
    Correo nvarchar(200) NOT NULL,
    Telefono nvarchar(50) NOT NULL,
    Direccion nvarchar(300) NOT NULL,
    PasswordHash nvarchar(200) NOT NULL
);

INSERT INTO @Admins (Nombre, Correo, Telefono, Direccion, PasswordHash)
VALUES
    (N'Ana Ríos', N'ana.rios@atlas.local', N'3001110001', N'Taller Ortesis, Calle 45 #12-08',
     N'$2a$11$E8rES18E88mpnP/bFJoTwOR9e/IBw/wCcGJannx3sjaNcttN0zen2'),
    (N'Diego Mora', N'diego.mora@atlas.local', N'3001110002', N'Taller Candelabro, Carrera 7 #32-16',
     N'$2a$11$8P8okTqVUfCrbSj8Yng02uClmKMGZdgUMS85trZsV1r.cJjTtDSei'),
    (N'Lucía Pardo', N'lucia.pardo@atlas.local', N'3001110003', N'Taller Ciudad, Avenida 68 #20-40',
     N'$2a$11$hP2BD0kADm9Zt/w83U2OZe45RZ6rJ19WEjBBfQm7WDc6yBqKmTDBa'),
    (N'Sofía León', N'sofia.leon@atlas.local', N'3001110004', N'Taller Profe Javier, Calle 100 #15-22',
     N'$2a$11$OocLq2akJbHG2NUoCuyrmuNWDCB99q3tlgeWS043Gc3E8/lvBmlUy');

INSERT INTO dbo.Usuarios (Nombre, Correo, PasswordHash, Telefono, Direccion, Rol)
SELECT a.Nombre, a.Correo, a.PasswordHash, a.Telefono, a.Direccion, N'Admin'
FROM @Admins a
WHERE NOT EXISTS (SELECT 1 FROM dbo.Usuarios u WHERE u.Correo = a.Correo);

INSERT INTO dbo.Ubicaciones (UsuarioId, Etiqueta, Direccion)
SELECT u.Id, N'Taller', a.Direccion
FROM @Admins a
INNER JOIN dbo.Usuarios u ON u.Correo = a.Correo
WHERE NOT EXISTS (SELECT 1 FROM dbo.Ubicaciones x WHERE x.UsuarioId = u.Id);

DECLARE @Modelos TABLE (
    Correo nvarchar(200) NOT NULL,
    Archivo nvarchar(260) NOT NULL,
    Nombre nvarchar(120) NOT NULL,
    Descripcion nvarchar(500) NOT NULL,
    Precio decimal(18, 2) NOT NULL
);

INSERT INTO @Modelos (Correo, Archivo, Nombre, Descripcion, Precio)
VALUES
    (N'ana.rios@atlas.local', N'OrtesisMano.stl', N'Órtesis de mano',
     N'Órtesis de mano. Taller de Ana Ríos.', 18.50),
    (N'ana.rios@atlas.local', N'OrtesisMano_v5.stl', N'Órtesis de mano v5',
     N'Quinta versión de la órtesis de mano. Taller de Ana Ríos.', 22.00),
    (N'ana.rios@atlas.local', N'OrtesisMeshV1.stl', N'Órtesis malla v1',
     N'Malla de órtesis. Taller de Ana Ríos.', 28.00),
    (N'diego.mora@atlas.local', N'CandelabroA_Candelabra.stl', N'Candelabro',
     N'Cuerpo del candelabro. Taller de Diego Mora.', 35.00),
    (N'diego.mora@atlas.local', N'CandelabroA_Candle.stl', N'Vela del candelabro',
     N'Vela suelta del candelabro. Taller de Diego Mora.', 4.50),
    (N'diego.mora@atlas.local', N'CandelabroA_Candle1.stl', N'Vela del candelabro 1',
     N'Segunda vela del candelabro. Taller de Diego Mora.', 4.50),
    (N'diego.mora@atlas.local', N'CandelabroA_Candle2.stl', N'Vela del candelabro 2',
     N'Tercera vela del candelabro. Taller de Diego Mora.', 4.50),
    (N'lucia.pardo@atlas.local', N'EdificioBase.stl', N'Base de edificio',
     N'Base para la maqueta. Taller de Lucía Pardo.', 40.00),
    (N'lucia.pardo@atlas.local', N'EdificioEdificio.stl', N'Edificio',
     N'Volumen del edificio. Taller de Lucía Pardo.', 55.00),
    (N'lucia.pardo@atlas.local', N'Capsula Pastillero.stl', N'Cápsula pastillero',
     N'Pastillero en cápsula. Taller de Lucía Pardo.', 6.00),
    (N'lucia.pardo@atlas.local', N'Enganche.stl', N'Enganche',
     N'Enganche completo. Taller de Lucía Pardo.', 3.50),
    (N'lucia.pardo@atlas.local', N'EngancheSeparadoEnganche.stl', N'Enganche separado',
     N'Pieza suelta del enganche. Taller de Lucía Pardo.', 3.00),
    (N'lucia.pardo@atlas.local', N'EngancheSeparadoEnganche.001.stl', N'Enganche separado 2',
     N'Segunda pieza suelta del enganche. Taller de Lucía Pardo.', 3.00),
    (N'sofia.leon@atlas.local', N'Configuración 1.stl', N'Configuración',
     N'Pieza de configuración. Taller de Sofía León.', 10.00),
    (N'sofia.leon@atlas.local', N'Soporte Pistola (Ensamblaje).stl', N'Soporte de pistola',
     N'Ensamblaje del soporte de pistola. Taller de Sofía León.', 24.00),
    (N'sofia.leon@atlas.local', N'Test Impresora Soporte Pistola.stl', N'Prueba de impresora',
     N'Pieza de prueba del soporte de pistola. Taller de Sofía León.', 6.00),
    (N'sofia.leon@atlas.local', N'baston_tapa_superior.stl', N'Tapa superior del bastón',
     N'Tapa superior del bastón. Taller de Sofía León.', 5.00),
    (N'sofia.leon@atlas.local', N'baston_tapa_inferior.stl', N'Tapa inferior del bastón',
     N'Tapa inferior del bastón. Taller de Sofía León.', 5.00),
    (N'sofia.leon@atlas.local', N'baston_pata_base.stl', N'Pata base del bastón',
     N'Pata base del bastón. Taller de Sofía León.', 8.00),
    (N'sofia.leon@atlas.local', N'tapa_seguro_bisagra_2.stl', N'Tapa seguro bisagra 2',
     N'Tapa de seguro de bisagra. Taller de Sofía León.', 3.00),
    (N'sofia.leon@atlas.local', N'tapa_seguro_bisagra_3.stl', N'Tapa seguro bisagra 3',
     N'Segunda tapa de seguro de bisagra. Taller de Sofía León.', 3.00);

DECLARE @Correo nvarchar(200), @Archivo nvarchar(260), @Nombre nvarchar(120),
        @Descripcion nvarchar(500), @Precio decimal(18, 2), @UsuarioId int, @Ruta nvarchar(500),
        @Sql nvarchar(max);

DECLARE modelos CURSOR LOCAL FAST_FORWARD FOR
    SELECT Correo, Archivo, Nombre, Descripcion, Precio FROM @Modelos;

OPEN modelos;
FETCH NEXT FROM modelos INTO @Correo, @Archivo, @Nombre, @Descripcion, @Precio;

WHILE @@FETCH_STATUS = 0
BEGIN
    SELECT @UsuarioId = Id FROM dbo.Usuarios WHERE Correo = @Correo;

    IF @UsuarioId IS NULL
        THROW 50010, 'No está el administrador al que se iba a asignar el modelo.', 1;

    IF EXISTS (SELECT 1 FROM dbo.Modelos WHERE Nombre = @Nombre)
        UPDATE dbo.Modelos
        SET UsuarioId = @UsuarioId
        WHERE Nombre = @Nombre AND UsuarioId IS NULL;
    ELSE
    BEGIN
        SET @Ruta = @Dir + N'\' + @Archivo;
        SET @Sql = N'
            INSERT INTO dbo.Modelos (Nombre, Descripcion, ArchivoStl, Precio, Activo, UsuarioId)
            SELECT @Nombre, @Descripcion, BulkColumn, @Precio, 1, @UsuarioId
            FROM OPENROWSET(BULK N''' + REPLACE(@Ruta, N'''', N'''''') + N''', SINGLE_BLOB) AS archivo;';

        EXEC sys.sp_executesql
            @Sql,
            N'@Nombre nvarchar(120), @Descripcion nvarchar(500), @Precio decimal(18, 2), @UsuarioId int',
            @Nombre = @Nombre,
            @Descripcion = @Descripcion,
            @Precio = @Precio,
            @UsuarioId = @UsuarioId;
    END

    FETCH NEXT FROM modelos INTO @Correo, @Archivo, @Nombre, @Descripcion, @Precio;
END

CLOSE modelos;
DEALLOCATE modelos;

SELECT u.Nombre AS Administrador, u.Correo, m.Nombre AS Modelo, m.Precio
FROM dbo.Modelos m
INNER JOIN dbo.Usuarios u ON u.Id = m.UsuarioId
WHERE u.Correo IN (
    N'ana.rios@atlas.local', N'diego.mora@atlas.local',
    N'lucia.pardo@atlas.local', N'sofia.leon@atlas.local')
ORDER BY u.Nombre, m.Nombre;
GO
