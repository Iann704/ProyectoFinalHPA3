using Atlas.Pedidos;

namespace Atlas.Web.Models;

public class AdminPedidosViewModel
{
    public string? FiltroEstado { get; set; }
    public List<PedidoVista> Pedidos { get; set; } = [];
    public List<PedidoVista> Realizados { get; set; } = [];
    public PedidoVista? Seleccionado { get; set; }
    public List<DetallePedidoVista> Detalle { get; set; } = [];
    public int? PiezaId { get; set; }
    public int Cantidad => Realizados.Count;
    public decimal TotalSinCancelados => Realizados
        .Where(p => p.Estado != EstadosPedido.Cancelado)
        .Sum(p => p.Total);

    public int Conteo(string estado) => Realizados.Count(p => p.Estado == estado);

    public DetallePedidoVista? Pieza =>
        Detalle.FirstOrDefault(d => d.ModeloId == PiezaId) ?? Detalle.FirstOrDefault();
}
