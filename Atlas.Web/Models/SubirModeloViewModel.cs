using System.ComponentModel.DataAnnotations;

namespace Atlas.Web.Models;

public class SubirModeloViewModel
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(120)]
    public string Nombre { get; set; } = "";

    [Display(Name = "Descripción")]
    [MaxLength(500)]
    public string? Descripcion { get; set; }

    [Range(0.01, 100000, ErrorMessage = "El precio debe ser mayor que 0 y hasta 100000.")]
    public decimal Precio { get; set; }

    public IFormFile? ArchivoStl { get; set; }
}
