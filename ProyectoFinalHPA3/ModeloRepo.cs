using System.Data;
using Microsoft.Data.SqlClient;

namespace ProyectoFinalHPA3;

public static class ModeloRepo
{
    // Lista del catálogo. No trae el archivo STL (pesa mucho), solo los datos de la lista.
    public static List<Modelo3D> ObtenerActivos()
    {
        var lista = new List<Modelo3D>();
        using var con = Db.Abrir();
        using var cmd = new SqlCommand(
            @"SELECT Id, Nombre, Descripcion, AnchoMm, AltoMm,
                     ProfundoMm, Triangulos, Precio, Imagen
              FROM Modelos WHERE Activo = 1 ORDER BY Nombre", con);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            lista.Add(new Modelo3D
            {
                Id = r.GetInt32(0),
                Nombre = r.GetString(1),
                Descripcion = r.IsDBNull(2) ? null : r.GetString(2),
                AnchoMm = r.IsDBNull(3) ? null : r.GetDecimal(3),
                AltoMm = r.IsDBNull(4) ? null : r.GetDecimal(4),
                ProfundoMm = r.IsDBNull(5) ? null : r.GetDecimal(5),
                Triangulos = r.IsDBNull(6) ? null : r.GetInt32(6),
                Precio = r.GetDecimal(7),
                Imagen = r.IsDBNull(8) ? null : (byte[])r.GetValue(8)
            });
        }
        return lista;
    }

    // Inserta un modelo nuevo con su archivo STL y devuelve el Id creado
    // Inserta un modelo nuevo con su archivo STL y su imagen, y devuelve el Id creado
    public static int Agregar(Modelo3D m, byte[] stl, byte[]? imagen)
    {
        using var con = Db.Abrir();
        using var cmd = new SqlCommand(
            @"INSERT INTO Modelos (Nombre, Descripcion, ArchivoStl, Imagen,
                               AnchoMm, AltoMm, ProfundoMm, Triangulos, Precio)
          OUTPUT INSERTED.Id
          VALUES (@n, @d, @stl, @img, @a, @h, @p, @t, @pr)", con);
        cmd.Parameters.AddWithValue("@n", m.Nombre);
        cmd.Parameters.AddWithValue("@d", (object?)m.Descripcion ?? DBNull.Value);
        cmd.Parameters.Add("@stl", SqlDbType.VarBinary, -1).Value = stl;
        cmd.Parameters.Add("@img", SqlDbType.VarBinary, -1).Value = (object?)imagen ?? DBNull.Value;
        cmd.Parameters.AddWithValue("@a", (object?)m.AnchoMm ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@h", (object?)m.AltoMm ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@p", (object?)m.ProfundoMm ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@t", (object?)m.Triangulos ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@pr", m.Precio);
        return (int)cmd.ExecuteScalar()!;
    }

    // Devuelve el archivo STL de un modelo (solo se pide al abrir el visor)
    public static byte[]? ObtenerStl(int id)
    {
        using var con = Db.Abrir();
        using var cmd = new SqlCommand("SELECT ArchivoStl FROM Modelos WHERE Id = @id", con);
        cmd.Parameters.AddWithValue("@id", id);
        return cmd.ExecuteScalar() as byte[];
    }

    public static void GuardarImagen(int id, byte[] png)
    {
        using var con = Db.Abrir();
        using var cmd = new SqlCommand(
            "UPDATE Modelos SET Imagen = @i WHERE Id = @id", con);
        cmd.Parameters.AddWithValue("@i", png);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    // Todos los modelos, incluidos los ocultos (para el admin)
    public static List<ModeloAdminVista> ObtenerTodosAdmin()
    {
        var lista = new List<ModeloAdminVista>();
        using var con = Db.Abrir();
        using var cmd = new SqlCommand(
            @"SELECT Id, Nombre, Descripcion, AnchoMm, AltoMm, ProfundoMm,
                 Triangulos, Precio, Activo
          FROM Modelos ORDER BY Nombre", con);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            lista.Add(new ModeloAdminVista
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
            });
        }
        return lista;
    }

    public static void Actualizar(int id, string nombre, string? descripcion, decimal precio, bool activo)
    {
        using var con = Db.Abrir();
        using var cmd = new SqlCommand(
            @"UPDATE Modelos
          SET Nombre = @n, Descripcion = @d, Precio = @p, Activo = @a
          WHERE Id = @id", con);
        cmd.Parameters.AddWithValue("@n", nombre);
        cmd.Parameters.AddWithValue("@d", (object?)descripcion ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@p", precio);
        cmd.Parameters.AddWithValue("@a", activo);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }
}