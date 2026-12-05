using System.ComponentModel.DataAnnotations;

namespace MascotasCostaRica.Application.Dtos;

public class MascotaDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La especie es obligatoria.")]
    [StringLength(50, ErrorMessage = "La especie no puede superar los 50 caracteres.")]
    public string Especie { get; set; } = string.Empty;

    [Range(0, 100, ErrorMessage = "La edad debe ser mayor o igual a 0.")]
    public int Edad { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un dueño.")]
    public int DuennoId { get; set; }

    /// <summary>Solo lectura: se llena al consultar.</summary>
    public string NombreDuenno { get; set; } = string.Empty;
}
