using Atlas.Carrito;
using Atlas.Usuarios;

namespace Atlas.Web.Models;

public class CarritoViewModel
{
    public List<CarritoItemVista> Items { get; set; } = [];
    public decimal Total => Items.Sum(i => i.Subtotal);
    public List<Ubicacion> Ubicaciones { get; set; } = [];
    public string? Notas { get; set; }
    public bool PuedeConfirmar => Items.Count > 0 && Ubicaciones.Count > 0;
}
