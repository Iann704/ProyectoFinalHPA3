using Atlas.Datos;

namespace Atlas.Carrito;

public class CarritoRepo : ICarritoRepo
{
    public void Agregar(int usuarioId, int modeloId, int cantidad)
    {
        Procedimiento.Ejecutar("dbo.usp_AgregarAlCarrito", cmd =>
        {
            cmd.Parameters.AddWithValue("@UsuarioId", usuarioId);
            cmd.Parameters.AddWithValue("@ModeloId", modeloId);
            cmd.Parameters.AddWithValue("@Cantidad", cantidad);
        });
    }

    public List<CarritoItemVista> Obtener(int usuarioId)
    {
        return Procedimiento.Leer("dbo.usp_ObtenerCarrito", r => new CarritoItemVista
        {
            ModeloId = r.GetInt32(0),
            Nombre = r.GetString(1),
            PrecioUnitario = r.GetDecimal(2),
            Cantidad = r.GetInt32(3),
            ColorImpresion = r.IsDBNull(4) ? null : r.GetString(4)
        }, cmd => cmd.Parameters.AddWithValue("@UsuarioId", usuarioId));
    }

    public void CambiarCantidad(int usuarioId, int modeloId, int cantidad)
    {
        Procedimiento.Ejecutar("dbo.usp_CambiarCantidadCarrito", cmd =>
        {
            cmd.Parameters.AddWithValue("@Cantidad", cantidad);
            cmd.Parameters.AddWithValue("@UsuarioId", usuarioId);
            cmd.Parameters.AddWithValue("@ModeloId", modeloId);
        });
    }

    public void GuardarColor(int usuarioId, int modeloId, string color)
    {
        Procedimiento.Ejecutar("dbo.usp_GuardarColorCarrito", cmd =>
        {
            cmd.Parameters.AddWithValue("@Color", color);
            cmd.Parameters.AddWithValue("@UsuarioId", usuarioId);
            cmd.Parameters.AddWithValue("@ModeloId", modeloId);
        });
    }

    public void Quitar(int usuarioId, int modeloId)
    {
        Procedimiento.Ejecutar("dbo.usp_QuitarDelCarrito", cmd =>
        {
            cmd.Parameters.AddWithValue("@UsuarioId", usuarioId);
            cmd.Parameters.AddWithValue("@ModeloId", modeloId);
        });
    }
}
