namespace Atlas.Pedidos;

public static class EstadosPedido
{
    public const string Pendiente = "Pendiente";
    public const string EnImpresion = "En impresion";
    public const string Listo = "Listo";
    public const string Entregado = "Entregado";
    public const string Cancelado = "Cancelado";

    public static readonly string[] Todos = [Pendiente, EnImpresion, Listo, Entregado, Cancelado];

    private static readonly HashSet<string> Activos =
        new(StringComparer.Ordinal) { Pendiente, EnImpresion, Listo };

    public static bool EsConocido(string estado) => Todos.Contains(estado);

    public static string NormalizarTab(string tab)
        => tab is "Entregados" or "Cancelados" ? tab : "Activos";

    public static IEnumerable<PedidoVista> Filtrar(string tab, IEnumerable<PedidoVista> pedidos)
        => tab switch
        {
            "Entregados" => pedidos.Where(p => p.Estado == Entregado),
            "Cancelados" => pedidos.Where(p => p.Estado == Cancelado),
            _ => pedidos.Where(p => Activos.Contains(p.Estado))
        };
}
