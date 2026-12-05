namespace MascotasCostaRica.Domain;

/// <summary>
/// Cita medica de una mascota. El historial de la mascota es la lista de sus citas.
/// </summary>
public class Cita
{
    public int Id { get; set; }

    public int MascotaId { get; set; }

    /// <summary>Fecha y hora de la cita.</summary>
    public DateTime Fecha { get; set; }

    public string Motivo { get; set; } = string.Empty;

    public virtual Mascota? Mascota { get; set; }
}
