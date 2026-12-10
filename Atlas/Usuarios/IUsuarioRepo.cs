namespace Atlas.Usuarios;

public interface IUsuarioRepo
{
    bool Registrar(string nombre, string correo, string password,
                   string? telefono = null, string? direccion = null);

    Usuario? Login(string correo, string password);

    Usuario? Obtener(int id);

    void ActualizarPerfil(int id, string nombre, string? telefono);

    List<Ubicacion> ListarUbicaciones(int usuarioId);

    void AgregarUbicacion(int usuarioId, string etiqueta, string direccion);

    bool ActualizarUbicacion(int usuarioId, int id, string etiqueta, string direccion);

    bool EliminarUbicacion(int usuarioId, int id);
}
