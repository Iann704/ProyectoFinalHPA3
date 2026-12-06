using Microsoft.Data.SqlClient;

namespace ProyectoFinalHPA3;

public static class CarritoRepo
{
    public static void Agregar(int usuarioId, int modeloId, int cantidad)
    {
        using var con = Db.Abrir();
        using var cmd = new SqlCommand(
            @"UPDATE CarritoItems SET Cantidad = Cantidad + @c
              WHERE UsuarioId = @u AND ModeloId = @m;
              IF @@ROWCOUNT = 0
                  INSERT INTO CarritoItems (UsuarioId, ModeloId, Cantidad)
                  VALUES (@u, @m, @c);", con);
        cmd.Parameters.AddWithValue("@u", usuarioId);
        cmd.Parameters.AddWithValue("@m", modeloId);
        cmd.Parameters.AddWithValue("@c", cantidad);
        cmd.ExecuteNonQuery();
    }

    public static List<CarritoItemVista> Obtener(int usuarioId)
    {
        var lista = new List<CarritoItemVista>();
        using var con = Db.Abrir();
        using var cmd = new SqlCommand(
            @"SELECT c.ModeloId, m.Nombre, m.Precio, c.Cantidad
              FROM CarritoItems c
              JOIN Modelos m ON m.Id = c.ModeloId
              WHERE c.UsuarioId = @u
              ORDER BY m.Nombre", con);
        cmd.Parameters.AddWithValue("@u", usuarioId);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            lista.Add(new CarritoItemVista
            {
                ModeloId = r.GetInt32(0),
                Nombre = r.GetString(1),
                PrecioUnitario = r.GetDecimal(2),
                Cantidad = r.GetInt32(3)
            });
        }
        return lista;
    }

    public static void CambiarCantidad(int usuarioId, int modeloId, int cantidad)
    {
        using var con = Db.Abrir();
        using var cmd = new SqlCommand(
            "UPDATE CarritoItems SET Cantidad = @c WHERE UsuarioId = @u AND ModeloId = @m", con);
        cmd.Parameters.AddWithValue("@c", cantidad);
        cmd.Parameters.AddWithValue("@u", usuarioId);
        cmd.Parameters.AddWithValue("@m", modeloId);
        cmd.ExecuteNonQuery();
    }

    public static void Quitar(int usuarioId, int modeloId)
    {
        using var con = Db.Abrir();
        using var cmd = new SqlCommand(
            "DELETE FROM CarritoItems WHERE UsuarioId = @u AND ModeloId = @m", con);
        cmd.Parameters.AddWithValue("@u", usuarioId);
        cmd.Parameters.AddWithValue("@m", modeloId);
        cmd.ExecuteNonQuery();
    }
}