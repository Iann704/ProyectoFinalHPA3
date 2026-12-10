namespace Atlas.Pedidos;

public interface IPedidoRepo
{
    int Crear(int usuarioId, string? direccion, string? notas);
    List<PedidoVista> ObtenerTodos(string? estado);
    List<PedidoVista> ObtenerPorUsuario(int usuarioId);
    List<DetallePedidoVista> ObtenerDetalle(int pedidoId);
    void CambiarEstado(int pedidoId, string estado);
}
