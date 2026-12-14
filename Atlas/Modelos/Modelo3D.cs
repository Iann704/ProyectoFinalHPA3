namespace Atlas.Modelos;

public class Modelo3D
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string? Descripcion { get; set; }
    public decimal? AnchoMm { get; set; }
    public decimal? AltoMm { get; set; }
    public decimal? ProfundoMm { get; set; }
    public int? Triangulos { get; set; }
    public double? VolumenMm3 { get; set; }
    public decimal Precio { get; set; }
    public byte[]? Imagen { get; set; }
    public string? PublicadoPor { get; set; }
}