using Atlas.Datos;
using Atlas.Seguridad;
using Microsoft.Data.SqlClient;

namespace Atlas.Usuarios;

public class UsuarioRepo : IUsuarioRepo
{
    private readonly IEncriptadorContrasena _encriptador;

    public UsuarioRepo(IEncriptadorContrasena encriptador)
    {
        _encriptador = encriptador;
    }

    // Devuelve true si se creó; false si el correo ya existe
    public bool Registrar(string nombre, string correo, string password,
                          string? telefono = null, string? direccion = null)
    {
        string hash = _encriptador.Encriptar(password);
        try
        {
            Procedimiento.Ejecutar("dbo.usp_RegistrarUsuario", cmd =>
            {
                cmd.Parameters.AddWithValue("@Nombre", nombre);
                cmd.Parameters.AddWithValue("@Correo", correo.Trim().ToLower());
                cmd.Parameters.AddWithValue("@PasswordHash", hash);
                cmd.Parameters.AddWithValue("@Telefono", (object?)telefono ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Direccion", (object?)direccion ?? DBNull.Value);
            });
            return true;
        }
        catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
        {
            return false; // correo duplicado
        }
    }

    // Devuelve el usuario si las credenciales son correctas; null si no
    public Usuario? Login(string correo, string password)
    {
        return Procedimiento.LeerUno("dbo.usp_LoginUsuario", r =>
        {
            string hash = r.GetString(3);
            if (!_encriptador.Coincide(password, hash)) return null;

            return new Usuario
            {
                Id = r.GetInt32(0),
                Nombre = r.GetString(1),
                Correo = r.GetString(2),
                Telefono = r.IsDBNull(4) ? null : r.GetString(4),
                Direccion = r.IsDBNull(5) ? null : r.GetString(5),
                Rol = r.GetString(6)
            };
        }, cmd => cmd.Parameters.AddWithValue("@Correo", correo.Trim().ToLower()));
    }

    public Usuario? Obtener(int id)
    {
        return Procedimiento.LeerUno("dbo.usp_ObtenerUsuario", r => new Usuario
        {
            Id = id,
            Nombre = r.GetString(0),
            Correo = r.GetString(1),
            Telefono = r.IsDBNull(2) ? null : r.GetString(2),
            Direccion = r.IsDBNull(3) ? null : r.GetString(3),
            Rol = r.GetString(4)
        }, cmd => cmd.Parameters.AddWithValue("@Id", id));
    }

    public void ActualizarPerfil(int id, string nombre, string? telefono)
    {
        Procedimiento.Ejecutar("dbo.usp_ActualizarPerfil", cmd =>
        {
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Nombre", nombre);
            cmd.Parameters.AddWithValue("@Telefono", (object?)telefono ?? DBNull.Value);
        });
    }

    public List<Ubicacion> ListarUbicaciones(int usuarioId)
    {
        return Procedimiento.Leer("dbo.usp_ListarUbicaciones", r => new Ubicacion
        {
            Id = r.GetInt32(0),
            Etiqueta = r.GetString(1),
            Direccion = r.GetString(2)
        }, cmd => cmd.Parameters.AddWithValue("@UsuarioId", usuarioId));
    }

    public void AgregarUbicacion(int usuarioId, string etiqueta, string direccion)
    {
        Procedimiento.Ejecutar("dbo.usp_AgregarUbicacion", cmd =>
        {
            cmd.Parameters.AddWithValue("@UsuarioId", usuarioId);
            cmd.Parameters.AddWithValue("@Etiqueta", etiqueta);
            cmd.Parameters.AddWithValue("@Direccion", direccion);
        });
    }

    public bool ActualizarUbicacion(int usuarioId, int id, string etiqueta, string direccion)
    {
        var filas = Procedimiento.Escalar("dbo.usp_ActualizarUbicacion", cmd =>
        {
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@UsuarioId", usuarioId);
            cmd.Parameters.AddWithValue("@Etiqueta", etiqueta);
            cmd.Parameters.AddWithValue("@Direccion", direccion);
        });
        return Convert.ToInt32(filas) > 0;
    }

    public bool EliminarUbicacion(int usuarioId, int id)
    {
        var filas = Procedimiento.Escalar("dbo.usp_EliminarUbicacion", cmd =>
        {
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@UsuarioId", usuarioId);
        });
        return Convert.ToInt32(filas) > 0;
    }
}
