using Atlas.Carrito;

namespace Atlas.Pedidos;

public sealed record ConfirmarPedidoResultado(int PedidoId, string? Error)
{
    public bool Ok => Error is null;

    public static ConfirmarPedidoResultado Listo(int pedidoId) => new(pedidoId, null);

    public static ConfirmarPedidoResultado Fallo(string error) => new(0, error);
}

public sealed class ConfirmarPedido
{
    private readonly ICarritoRepo _carrito;
    private readonly IPedidoRepo _pedidos;

    public ConfirmarPedido(ICarritoRepo carrito, IPedidoRepo pedidos)
    {
        _carrito = carrito;
        _pedidos = pedidos;
    }

    public ConfirmarPedidoResultado Ejecutar(int usuarioId, string? direccion, string? notas)
    {
        var items = _carrito.Obtener(usuarioId);
        if (items.Count == 0)
            return ConfirmarPedidoResultado.Fallo("Tu carrito está vacío.");

        if (string.IsNullOrWhiteSpace(direccion))
            return ConfirmarPedidoResultado.Fallo("No tienes una dirección registrada. Actualiza tu cuenta para poder pedir.");

        string? notasLimpias = string.IsNullOrWhiteSpace(notas) ? null : notas.Trim();
        int pedidoId = _pedidos.Crear(usuarioId, direccion, notasLimpias);
        if (pedidoId == 0)
            return ConfirmarPedidoResultado.Fallo("Tu carrito está vacío.");

        return ConfirmarPedidoResultado.Listo(pedidoId);
    }
}
