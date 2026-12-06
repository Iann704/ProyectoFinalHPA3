using Microsoft.Data.SqlClient;

namespace ProyectoFinalHPA3;

public static class PedidoRepo
{
    // Devuelve el número del pedido creado, o 0 si el carrito estaba vacío
    public static int Crear(int usuarioId, string? direccion, string? notas)
    {
        using var con = Db.Abrir();
        using var tx = con.BeginTransaction();
        try
        {
            // 1. Leer el carrito con el precio ACTUAL de cada modelo
            var items = new List<(int ModeloId, int Cantidad, decimal Precio)>();
            using (var cmd = new SqlCommand(
                @"SELECT c.ModeloId, c.Cantidad, m.Precio
                  FROM CarritoItems c
                  JOIN Modelos m ON m.Id = c.ModeloId
                  WHERE c.UsuarioId = @u", con, tx))
            {
                cmd.Parameters.AddWithValue("@u", usuarioId);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                    items.Add((r.GetInt32(0), r.GetInt32(1), r.GetDecimal(2)));
            }

            if (items.Count == 0)
            {
                tx.Rollback();
                return 0;
            }

            decimal total = items.Sum(i => i.Cantidad * i.Precio);

            // 2. Crear el encabezado del pedido
            int pedidoId;
            using (var cmd = new SqlCommand(
                @"INSERT INTO Pedidos (UsuarioId, DireccionEntrega, Notas, Total)
                  OUTPUT INSERTED.Id
                  VALUES (@u, @d, @n, @t)", con, tx))
            {
                cmd.Parameters.AddWithValue("@u", usuarioId);
                cmd.Parameters.AddWithValue("@d", (object?)direccion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@n", (object?)notas ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@t", total);
                pedidoId = (int)cmd.ExecuteScalar()!;
            }

            // 3. Guardar cada modelo con el precio del momento
            foreach (var it in items)
            {
                using var cmd = new SqlCommand(
                    @"INSERT INTO DetallePedido (PedidoId, ModeloId, Cantidad, PrecioUnitario)
                      VALUES (@p, @m, @c, @pr)", con, tx);
                cmd.Parameters.AddWithValue("@p", pedidoId);
                cmd.Parameters.AddWithValue("@m", it.ModeloId);
                cmd.Parameters.AddWithValue("@c", it.Cantidad);
                cmd.Parameters.AddWithValue("@pr", it.Precio);
                cmd.ExecuteNonQuery();
            }

            // 4. Vaciar el carrito
            using (var cmd = new SqlCommand(
                "DELETE FROM CarritoItems WHERE UsuarioId = @u", con, tx))
            {
                cmd.Parameters.AddWithValue("@u", usuarioId);
                cmd.ExecuteNonQuery();
            }

            tx.Commit();
            return pedidoId;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    // Si estado es null, trae todos los pedidos
    public static List<PedidoVista> ObtenerTodos(string? estado)
    {
        var lista = new List<PedidoVista>();
        using var con = Db.Abrir();
        using var cmd = new SqlCommand(
            @"SELECT p.Id, p.Fecha, u.Nombre, u.Correo, u.Telefono,
                     p.DireccionEntrega, p.Estado, p.Total, p.Notas
              FROM Pedidos p
              JOIN Usuarios u ON u.Id = p.UsuarioId
              WHERE (@e IS NULL OR p.Estado = @e)
              ORDER BY p.Fecha DESC", con);
        cmd.Parameters.AddWithValue("@e", (object?)estado ?? DBNull.Value);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            lista.Add(new PedidoVista
            {
                Id = r.GetInt32(0),
                Fecha = r.GetDateTime(1),
                Cliente = r.GetString(2),
                Correo = r.GetString(3),
                Telefono = r.IsDBNull(4) ? null : r.GetString(4),
                Direccion = r.IsDBNull(5) ? null : r.GetString(5),
                Estado = r.GetString(6),
                Total = r.GetDecimal(7),
                Notas = r.IsDBNull(8) ? null : r.GetString(8)
            });
        }
        return lista;
    }

    public static List<DetallePedidoVista> ObtenerDetalle(int pedidoId)
    {
        var lista = new List<DetallePedidoVista>();
        using var con = Db.Abrir();
        using var cmd = new SqlCommand(
            @"SELECT m.Nombre, d.Cantidad, d.PrecioUnitario
              FROM DetallePedido d
              JOIN Modelos m ON m.Id = d.ModeloId
              WHERE d.PedidoId = @p
              ORDER BY m.Nombre", con);
        cmd.Parameters.AddWithValue("@p", pedidoId);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            lista.Add(new DetallePedidoVista
            {
                Nombre = r.GetString(0),
                Cantidad = r.GetInt32(1),
                PrecioUnitario = r.GetDecimal(2)
            });
        }
        return lista;
    }

    public static void CambiarEstado(int pedidoId, string estado)
    {
        using var con = Db.Abrir();
        using var cmd = new SqlCommand(
            "UPDATE Pedidos SET Estado = @e WHERE Id = @id", con);
        cmd.Parameters.AddWithValue("@e", estado);
        cmd.Parameters.AddWithValue("@id", pedidoId);
        cmd.ExecuteNonQuery();
    }
}