namespace Atlas.Usuarios;

public class Ubicacion
{
    public int Id { get; set; }
    public string Etiqueta { get; set; } = "";
    public string Direccion { get; set; } = "";

    public string Texto => $"{Etiqueta} — {Direccion}";
}
