using Atlas.Usuarios;

namespace Atlas.Web.Models;

public class PerfilViewModel
{
    public string Nombre { get; set; } = "";
    public string Correo { get; set; } = "";
    public string? Telefono { get; set; }
    public List<Ubicacion> Ubicaciones { get; set; } = [];
}
