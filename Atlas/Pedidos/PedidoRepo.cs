using Atlas.Datos;

namespace Atlas.Pedidos;

public class PedidoRepo : IPedidoRepo
{
    // Devuelve el número del pedido creado, o 0 si el carrito estaba vacío
    public int Crear(int usuarioId, string? direccion, string? notas)
    {
        return (int)Procedimiento.Escalar("dbo.usp_CrearPedido", cmd =>
        {
            cmd.Parameters.AddWithValue("@UsuarioId", usuarioId);
            cmd.Parameters.AddWithValue("@Direccion", (object?)direccion ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Notas", (object?)notas ?? DBNull.Value);
        })!;
    }

    // Si estado es null, trae todos los pedidos
    public List<PedidoVista> ObtenerTodos(string? estado)
    {
        return Procedimiento.Leer("dbo.usp_ListarPedidos", LeerPedido,
            cmd => cmd.Parameters.AddWithValue("@Estado", (object?)estado ?? DBNull.Value));
    }

    public List<PedidoVista> ObtenerPorUsuario(int usuarioId)
    {
        return Procedimiento.Leer("dbo.usp_ListarPedidosUsuario", LeerPedido,
            cmd => cmd.Parameters.AddWithValue("@UsuarioId", usuarioId));
    }

    public List<DetallePedidoVista> ObtenerDetalle(int pedidoId)
    {
        return Procedimiento.Leer("dbo.usp_ObtenerDetallePedido", r => new DetallePedidoVista
        {
            ModeloId = r.GetInt32(0),
            Nombre = r.GetString(1),
            Cantidad = r.GetInt32(2),
            PrecioUnitario = r.GetDecimal(3),
            ColorImpresion = r.IsDBNull(4) ? null : r.GetString(4)
        }, cmd => cmd.Parameters.AddWithValue("@PedidoId", pedidoId));
    }

    public void CambiarEstado(int pedidoId, string estado)
    {
        Procedimiento.Ejecutar("dbo.usp_CambiarEstadoPedido", cmd =>
        {
            cmd.Parameters.AddWithValue("@Estado", estado);
            cmd.Parameters.AddWithValue("@PedidoId", pedidoId);
        });
    }

    private static PedidoVista LeerPedido(System.Data.Common.DbDataReader r) => new()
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
    };
}
