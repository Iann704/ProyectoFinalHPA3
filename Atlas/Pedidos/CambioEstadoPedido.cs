namespace Atlas.Pedidos;

public sealed record CambioEstadoResultado(bool Encontrado, string? Error)
{
    public bool Ok => Encontrado && Error is null;

    public static CambioEstadoResultado Listo() => new(true, null);

    public static CambioEstadoResultado Fallo(string error) => new(true, error);

    public static CambioEstadoResultado NoEncontrado() => new(false, null);
}

public sealed class CambioEstadoPedido
{
    private readonly IPedidoRepo _pedidos;

    public CambioEstadoPedido(IPedidoRepo pedidos)
    {
        _pedidos = pedidos;
    }

    public CambioEstadoResultado Ejecutar(int pedidoId, string estado)
    {
        if (!EstadosPedido.EsConocido(estado))
            return CambioEstadoResultado.Fallo("Estado no válido.");

        var actual = _pedidos.ObtenerTodos(null).FirstOrDefault(p => p.Id == pedidoId);
        if (actual is null)
            return CambioEstadoResultado.NoEncontrado();

        if (actual.Estado == estado)
            return CambioEstadoResultado.Fallo("El pedido ya tiene ese estado.");

        _pedidos.CambiarEstado(pedidoId, estado);
        return CambioEstadoResultado.Listo();
    }
}
