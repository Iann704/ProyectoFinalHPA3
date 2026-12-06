using Microsoft.Data.SqlClient;

namespace ProyectoFinalHPA3;

public static class UsuarioRepo
{
    // Devuelve true si se creó; false si el correo ya existe
    public static bool Registrar(string nombre, string correo, string password,
                                 string? telefono = null, string? direccion = null)
    {
        string hash = BCrypt.Net.BCrypt.HashPassword(password);
        try
        {
            using var con = Db.Abrir();
            using var cmd = new SqlCommand(
                @"INSERT INTO Usuarios (Nombre, Correo, PasswordHash, Telefono, Direccion)
                  VALUES (@n, @c, @h, @t, @d)", con);
            cmd.Parameters.AddWithValue("@n", nombre);
            cmd.Parameters.AddWithValue("@c", correo.Trim().ToLower());
            cmd.Parameters.AddWithValue("@h", hash);
            cmd.Parameters.AddWithValue("@t", (object?)telefono ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@d", (object?)direccion ?? DBNull.Value);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
        {
            return false; // correo duplicado
        }
    }

    // Devuelve el usuario si las credenciales son correctas; null si no
    public static Usuario? Login(string correo, string password)
    {
        using var con = Db.Abrir();
        using var cmd = new SqlCommand(
            @"SELECT Id, Nombre, Correo, PasswordHash, Telefono, Direccion, Rol
              FROM Usuarios WHERE Correo = @c", con);
        cmd.Parameters.AddWithValue("@c", correo.Trim().ToLower());
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;

        string hash = r.GetString(3);
        bool ok;
        try { ok = BCrypt.Net.BCrypt.Verify(password, hash); }
        catch { ok = false; } // hash inválido (como el admin de prueba)
        if (!ok) return null;

        return new Usuario
        {
            Id = r.GetInt32(0),
            Nombre = r.GetString(1),
            Correo = r.GetString(2),
            Telefono = r.IsDBNull(4) ? null : r.GetString(4),
            Direccion = r.IsDBNull(5) ? null : r.GetString(5),
            Rol = r.GetString(6)
        };
    }
}