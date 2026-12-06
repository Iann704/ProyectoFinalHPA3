namespace ProyectoFinalHPA3;

public class CarritoItemVista
{
    public int ModeloId { get; set; }
    public string Nombre { get; set; } = "";
    public decimal PrecioUnitario { get; set; }
    public int Cantidad { get; set; }
    public decimal Subtotal => PrecioUnitario * Cantidad;
}