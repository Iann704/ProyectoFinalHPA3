namespace Atlas.Modelos;

public interface IModeloRepo
{
    List<Modelo3D> ListarActivos(string? busqueda = null, string orden = "nombre", int? usuarioId = null);
    Modelo3D? ObtenerPorId(int id, bool soloActivos = true);
    byte[]? ObtenerImagen(int id, int? usuarioId = null);
    byte[]? ObtenerStl(int id, int? usuarioId = null);
    int Agregar(Modelo3D m, byte[] stl, byte[]? imagen, int usuarioId);
    void GuardarImagen(int id, byte[] png);
    List<ModeloAdminVista> ObtenerTodosAdmin(int usuarioId);
    bool Actualizar(int id, int usuarioId, string nombre, string? descripcion, decimal precio, bool activo);
}
