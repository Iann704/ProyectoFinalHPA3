using System.Data;
using Atlas.Datos;

namespace Atlas.Modelos;

public class ModeloRepo : IModeloRepo
{
    // Catálogo web: sin imagen binaria (se sirve por /modelos/{id}/imagen)
    public List<Modelo3D> ListarActivos(string? busqueda = null, string orden = "nombre", int? usuarioId = null)
    {
        string? q = string.IsNullOrWhiteSpace(busqueda) ? null : busqueda.Trim();
        return Procedimiento.Leer("dbo.usp_BuscarModelosActivos", LeerModelo, cmd =>
        {
            cmd.Parameters.AddWithValue("@Busqueda", (object?)q ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Orden", orden);
            cmd.Parameters.AddWithValue("@UsuarioId", (object?)usuarioId ?? DBNull.Value);
        });
    }

    public Modelo3D? ObtenerPorId(int id, bool soloActivos = true)
    {
        return Procedimiento.LeerUno("dbo.usp_ObtenerModelo", LeerModelo, cmd =>
        {
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@SoloActivos", soloActivos);
        });
    }

    public byte[]? ObtenerImagen(int id, int? usuarioId = null)
    {
        return Procedimiento.Escalar("dbo.usp_ObtenerImagenModelo", cmd =>
        {
            cmd.Parameters.AddWithValue("@Id", id);
            if (usuarioId is int uid)
                cmd.Parameters.AddWithValue("@UsuarioId", uid);
        }) as byte[];
    }

    // Inserta un modelo nuevo con su archivo STL y su imagen, y devuelve el Id creado
    public int Agregar(Modelo3D m, byte[] stl, byte[]? imagen, int usuarioId)
    {
        return (int)Procedimiento.Escalar("dbo.usp_AgregarModelo", cmd =>
        {
            cmd.Parameters.AddWithValue("@UsuarioId", usuarioId);
            cmd.Parameters.AddWithValue("@Nombre", m.Nombre);
            cmd.Parameters.AddWithValue("@Descripcion", (object?)m.Descripcion ?? DBNull.Value);
            cmd.Parameters.Add("@ArchivoStl", SqlDbType.VarBinary, -1).Value = stl;
            cmd.Parameters.Add("@Imagen", SqlDbType.VarBinary, -1).Value = (object?)imagen ?? DBNull.Value;
            cmd.Parameters.AddWithValue("@AnchoMm", (object?)m.AnchoMm ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@AltoMm", (object?)m.AltoMm ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ProfundoMm", (object?)m.ProfundoMm ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Triangulos", (object?)m.Triangulos ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Precio", m.Precio);
        })!;
    }

    // Devuelve el archivo STL de un modelo (solo se pide al abrir el visor)
    public byte[]? ObtenerStl(int id, int? usuarioId = null)
    {
        return Procedimiento.Escalar("dbo.usp_ObtenerStlModelo", cmd =>
        {
            cmd.Parameters.AddWithValue("@Id", id);
            if (usuarioId is int uid)
                cmd.Parameters.AddWithValue("@UsuarioId", uid);
        }) as byte[];
    }

    public void GuardarImagen(int id, byte[] png)
    {
        Procedimiento.Ejecutar("dbo.usp_GuardarImagenModelo", cmd =>
        {
            cmd.Parameters.Add("@Imagen", SqlDbType.VarBinary, -1).Value = png;
            cmd.Parameters.AddWithValue("@Id", id);
        });
    }

    // Modelos del usuario, incluidos los ocultos
    public List<ModeloAdminVista> ObtenerTodosAdmin(int usuarioId)
    {
        return Procedimiento.Leer("dbo.usp_ListarModelosAdmin", r => new ModeloAdminVista
        {
            Id = r.GetInt32(0),
            Nombre = r.GetString(1),
            Descripcion = r.IsDBNull(2) ? null : r.GetString(2),
            AnchoMm = r.IsDBNull(3) ? null : r.GetDecimal(3),
            AltoMm = r.IsDBNull(4) ? null : r.GetDecimal(4),
            ProfundoMm = r.IsDBNull(5) ? null : r.GetDecimal(5),
            Triangulos = r.IsDBNull(6) ? null : r.GetInt32(6),
            Precio = r.GetDecimal(7),
            Activo = r.GetBoolean(8)
        }, cmd => cmd.Parameters.AddWithValue("@UsuarioId", usuarioId));
    }

    public bool Actualizar(int id, int usuarioId, string nombre, string? descripcion, decimal precio, bool activo)
    {
        var filas = Procedimiento.Escalar("dbo.usp_ActualizarModelo", cmd =>
        {
            cmd.Parameters.AddWithValue("@Nombre", nombre);
            cmd.Parameters.AddWithValue("@Descripcion", (object?)descripcion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Precio", precio);
            cmd.Parameters.AddWithValue("@Activo", activo);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@UsuarioId", usuarioId);
        });
        return filas is int n && n > 0;
    }

    private static Modelo3D LeerModelo(System.Data.Common.DbDataReader r) => new()
    {
        Id = r.GetInt32(0),
        Nombre = r.GetString(1),
        Descripcion = r.IsDBNull(2) ? null : r.GetString(2),
        AnchoMm = r.IsDBNull(3) ? null : r.GetDecimal(3),
        AltoMm = r.IsDBNull(4) ? null : r.GetDecimal(4),
        ProfundoMm = r.IsDBNull(5) ? null : r.GetDecimal(5),
        Triangulos = r.IsDBNull(6) ? null : r.GetInt32(6),
        Precio = r.GetDecimal(7),
        Imagen = r.GetInt32(8) == 1 ? Array.Empty<byte>() : null,
        PublicadoPor = r.FieldCount > 9 && !r.IsDBNull(9) ? r.GetString(9) : null
    };
}
