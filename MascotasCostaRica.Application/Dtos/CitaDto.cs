using System.ComponentModel.DataAnnotations;

namespace MascotasCostaRica.Application.Dtos;

public class CitaDto
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una mascota.")]
    public int MascotaId { get; set; }

    [Required(ErrorMessage = "La fecha y hora son obligatorias.")]
    public DateTime Fecha { get; set; } = DateTime.Today.AddDays(1).AddHours(8);

    [Required(ErrorMessage = "El motivo es obligatorio.")]
    [StringLength(300, ErrorMessage = "El motivo no puede superar los 300 caracteres.")]
    public string Motivo { get; set; } = string.Empty;

    /// <summary>Solo lectura: se llena al consultar.</summary>
    public string NombreMascota { get; set; } = string.Empty;

    /// <summary>Solo lectura: se llena al consultar.</summary>
    public string NombreDuenno { get; set; } = string.Empty;
}
