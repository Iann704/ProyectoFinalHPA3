using Atlas.Pedidos;

namespace Atlas.Web.Models;

public class PedidoClienteItemViewModel
{
    public PedidoVista Pedido { get; set; } = new();
    public List<DetallePedidoVista> Detalle { get; set; } = [];
}

public class PedidosClienteViewModel
{
    public string Tab { get; set; } = "Activos";
    public List<PedidoClienteItemViewModel> Pedidos { get; set; } = [];
}
