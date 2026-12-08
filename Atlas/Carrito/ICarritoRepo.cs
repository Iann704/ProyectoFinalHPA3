namespace Atlas.Carrito;

public interface ICarritoRepo
{
    void Agregar(int usuarioId, int modeloId, int cantidad);
    List<CarritoItemVista> Obtener(int usuarioId);
    void CambiarCantidad(int usuarioId, int modeloId, int cantidad);
    void GuardarColor(int usuarioId, int modeloId, string color);
    void Quitar(int usuarioId, int modeloId);
}
