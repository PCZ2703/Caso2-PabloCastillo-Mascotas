namespace MascotasCostaRica.Domain;

/// <summary>
/// Mascota atendida en la clinica, asociada a un duenno.
/// </summary>
public class Mascota
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Especie { get; set; } = string.Empty;

    /// <summary>Edad en años; nunca negativa.</summary>
    public int Edad { get; set; }

    public int DuennoId { get; set; }

    public virtual Duenno? Duenno { get; set; }

    public virtual ICollection<Cita> Citas { get; set; } = new List<Cita>();
}
