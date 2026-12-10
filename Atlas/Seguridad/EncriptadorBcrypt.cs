namespace Atlas.Seguridad;

public sealed class EncriptadorBcrypt : IEncriptadorContrasena
{
    public string Encriptar(string contrasena)
        => BCrypt.Net.BCrypt.HashPassword(contrasena);

    public bool Coincide(string contrasena, string hash)
    {
        try
        {
            return BCrypt.Net.BCrypt.Verify(contrasena, hash);
        }
        catch
        {
            return false;
        }
    }
}
