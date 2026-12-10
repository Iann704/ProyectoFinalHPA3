namespace Atlas.Seguridad;

public interface IEncriptadorContrasena
{
    string Encriptar(string contrasena);
    bool Coincide(string contrasena, string hash);
}
