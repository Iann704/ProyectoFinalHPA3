namespace Atlas.Modelos;

public sealed record CargaModeloResultado(int Id, string Nombre, string? Campo, string? Mensaje)
{
    public bool Ok => Mensaje is null;

    public static CargaModeloResultado Listo(int id, string nombre) => new(id, nombre, null, null);

    public static CargaModeloResultado Error(string campo, string mensaje) => new(0, "", campo, mensaje);
}

public sealed class CargaModelo
{
    public const long MaxBytes = 50L * 1024 * 1024;

    private readonly IModeloRepo _modelos;

    public CargaModelo(IModeloRepo modelos)
    {
        _modelos = modelos;
    }

    public CargaModeloResultado Ejecutar(
        string nombreArchivo,
        long longitud,
        decimal precio,
        Func<byte[]> leerStl,
        string? nombre,
        string? descripcion,
        int usuarioId)
    {
        if (!nombreArchivo.EndsWith(".stl", StringComparison.OrdinalIgnoreCase))
            return CargaModeloResultado.Error("ArchivoStl", "Solo se permiten archivos .stl.");

        if (longitud > MaxBytes)
            return CargaModeloResultado.Error("ArchivoStl", "El archivo no puede superar 50 MB.");

        if (precio <= 0)
            return CargaModeloResultado.Error("Precio", "El precio debe ser mayor que 0.");

        byte[] stl = OrientacionStl.Normalizar(leerStl());

        MallaStl malla;
        try
        {
            malla = StlReader.Leer(stl);
        }
        catch
        {
            return CargaModeloResultado.Error("ArchivoStl", "No se pudo leer el archivo STL.");
        }

        if (malla.Triangulos == 0)
            return CargaModeloResultado.Error("ArchivoStl", "El archivo no es un STL válido (sin triángulos).");

        string nombreLimpio = string.IsNullOrWhiteSpace(nombre)
            ? Path.GetFileNameWithoutExtension(nombreArchivo)
            : nombre.Trim();

        if (nombreLimpio.Length > 120)
            nombreLimpio = nombreLimpio[..120];

        string? descripcionLimpia = string.IsNullOrWhiteSpace(descripcion)
            ? null
            : descripcion.Trim();
        if (descripcionLimpia is { Length: > 500 })
            descripcionLimpia = descripcionLimpia[..500];

        var modelo = new Modelo3D
        {
            Nombre = nombreLimpio,
            Descripcion = descripcionLimpia,
            AnchoMm = Math.Round((decimal)malla.Ancho, 2),
            AltoMm = Math.Round((decimal)malla.Alto, 2),
            ProfundoMm = Math.Round((decimal)malla.Profundo, 2),
            Triangulos = malla.Triangulos,
            Precio = Math.Round(precio, 2)
        };

        int id = _modelos.Agregar(modelo, stl, null, usuarioId);
        return CargaModeloResultado.Listo(id, nombreLimpio);
    }
}
