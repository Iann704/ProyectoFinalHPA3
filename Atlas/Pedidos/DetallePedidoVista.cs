namespace Atlas.Pedidos;

public class DetallePedidoVista
{
    public int ModeloId { get; set; }
    public string Nombre { get; set; } = "";
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public string? ColorImpresion { get; set; }
    public decimal Subtotal => PrecioUnitario * Cantidad;
}