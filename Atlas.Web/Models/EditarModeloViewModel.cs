using System.ComponentModel.DataAnnotations;
using Atlas.Modelos;

namespace Atlas.Web.Models;

public class EditarModeloViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(120)]
    public string Nombre { get; set; } = "";

    [MaxLength(500)]
    public string? Descripcion { get; set; }

    [Range(0.01, 100000, ErrorMessage = "El precio debe ser mayor que 0 y hasta 100000.")]
    public decimal Precio { get; set; }

    public bool Activo { get; set; } = true;
    public decimal? AnchoMm { get; set; }
    public decimal? AltoMm { get; set; }
    public decimal? ProfundoMm { get; set; }
    public int? Triangulos { get; set; }
    public double VolumenMm3 { get; set; }
    public double AreaMm2 { get; set; }
    public DesgloseCotizacion? Desglose { get; set; }
}

public class EditarModelosListaViewModel
{
    public List<ModeloAdminVista> Modelos { get; set; } = [];
    public EditarModeloViewModel? Seleccionado { get; set; }
}
