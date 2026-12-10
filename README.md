# ATLAS

<p align="center">
  <img src="Atlas.Resources/Public/Logo/atlas-logo-horizontal.svg" alt="ATLAS" width="280">
</p>

Biblioteca web de modelos 3D para impresión. El catálogo es público: cualquiera ve los modelos marcados como públicos, sin cuenta. La cuenta hace falta al registrar la compra. Un administrador publica modelos y también puede comprar los de otro administrador. Los pedidos pasan por Pendiente, En impresion, Listo, Entregado y Cancelado.

El logo de la interfaz es el de `Atlas.Resources/Public/Logo`: el horizontal a color en el inicio de sesión y el horizontal blanco en la cabecera, el pie y el panel de administración. El icono `atlas-icono.svg` es el favicon.

## Interfaz

Inicio de sesión. La biblioteca se puede ver sin cuenta.

![Inicio de sesión](docs/uso/login.png)

El registro pide nombre, correo y contraseña. El teléfono y la dirección son opcionales. Si se escribe una dirección, queda como ubicación de entrega.

![Crear cuenta](docs/uso/registro.png)

El catálogo lista los modelos públicos, con la vista previa, búsqueda por nombre o descripción y orden por nombre o precio.

![Catálogo](docs/uso/catalogo.png)

En el detalle se orbita el STL, se cambia a malla y se agrega una cantidad al carrito.

![Visor del modelo](docs/uso/detalle.png)

El carrito elige el color de impresión y una ubicación de entrega. Las notas son opcionales. Confirmar muestra el resumen, congela el precio y vacía el carrito.

![Carrito](docs/uso/carrito.png)

En el perfil se cambian el nombre y el teléfono, y se agregan, renombran o quitan las ubicaciones de entrega.

![Perfil](docs/uso/perfil.png)

Mis pedidos separa Activos, Entregados y Cancelados.

![Mis pedidos](docs/uso/pedidos.png)

El panel de administración resume los pedidos. Al hacer clic se abre el detalle, con la vista previa de la pieza en el color elegido y el cambio de estado.

![Panel de administración](docs/uso/admin.png)

Subir modelo mide el STL, muestra la pieza y cotiza filamento, energía y máquina. El precio del catálogo puede tomar el precio sugerido.

![Subir modelo](docs/uso/subir.png)

Editar modelos lista la biblioteca del taller. Ahí se previsualiza la pieza, se cotiza y se cambian el nombre, la descripción, el precio y si el modelo es público.

![Editar modelos](docs/uso/editar.png)

La aplicación es ASP.NET Core MVC (`Atlas.Web`) sobre SQL Server. La lógica y el acceso a datos están en `Atlas`. La base se crea con los scripts de `Atlas.Database`. Los STL de ejemplo están en `Atlas.Resources`.

## Requisitos

- .NET 10 SDK
- SQL Server en `localhost`, con `sqlcmd`
- Permiso de administrador de la instancia para ejecutar los scripts

## Base de datos

Desde la raíz del repositorio, esto borra `ProyectoFinal` si existe y vuelve a ejecutar los cuatro scripts de `Atlas.Database`:

```powershell
powershell -ExecutionPolicy Bypass -File .\Atlas.Database\recrear.ps1
```

Eso crea la base, los procedimientos, el login `atlas_app` (clave `Atlas.app#2026`) y la semilla. La aplicación usa esa cuenta; la cadena está en `Atlas.Web/appsettings.json`.

La semilla es `04_datos_prueba.sql`. Crea los cuatro talleres y carga sus STL con `OPENROWSET` desde `Atlas.Resources\STL Examples`. El script de PowerShell le pasa esa carpeta. El servicio de SQL Server tiene que poder leerla. Los archivos de más de 15 MB de esa carpeta no se cargan. El script guarda el STL, el precio y el autor. La vista previa del catálogo se guarda la primera vez que alguien con sesión abre el modelo.

## Ejecutar

```powershell
dotnet run --project Atlas.Web --launch-profile http
```

Abre http://localhost:5193. La solución es `Atlas.slnx`.

Para probar como cliente, crea una cuenta en Registro. Sin una ubicación de entrega el carrito no deja confirmar el pedido. La dirección del registro queda guardada; las demás se administran en Perfil.

## Usuarios de prueba

Los cuatro talleres entran con la clave `Impresora#2026` y tienen una ubicación de entrega, así que también pueden hacer un pedido:

| Nombre | Correo | Taller |
| --- | --- | --- |
| Ana Ríos | ana.rios@atlas.local | Órtesis |
| Diego Mora | diego.mora@atlas.local | Candelabro |
| Lucía Pardo | lucia.pardo@atlas.local | Ciudad |
| Sofía León | sofia.leon@atlas.local | Soportes |

`01_esquema.sql` además deja un administrador sin dirección ni modelos: `admin@atlas.local` / `Admin#2026`. Sirve para el panel de pedidos, no para comprar.
