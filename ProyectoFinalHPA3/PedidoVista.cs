namespace ProyectoFinalHPA3;

public class PedidoVista
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public string Cliente { get; set; } = "";
    public string Correo { get; set; } = "";
    public string? Telefono { get; set; }
    public string? Direccion { get; set; }
    public string Estado { get; set; } = "";
    public decimal Total { get; set; }
    public string? Notas { get; set; }
}