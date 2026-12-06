namespace ProyectoFinalHPA3;

public class ModeloAdminVista
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string? Descripcion { get; set; }
    public decimal Precio { get; set; }
    public bool Activo { get; set; }
    public decimal? AnchoMm { get; set; }
    public decimal? AltoMm { get; set; }
    public decimal? ProfundoMm { get; set; }
    public int? Triangulos { get; set; }
}