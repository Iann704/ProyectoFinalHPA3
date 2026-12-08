namespace Atlas.Carrito;

public class CarritoItemVista
{
    public int ModeloId { get; set; }
    public string Nombre { get; set; } = "";
    public decimal PrecioUnitario { get; set; }
    public int Cantidad { get; set; }
    public string? ColorImpresion { get; set; }
    public decimal Subtotal => PrecioUnitario * Cantidad;
}