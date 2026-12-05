namespace MascotasCostaRica.Domain;

/// <summary>
/// Cliente de la clinica: persona duenna de una o varias mascotas.
/// </summary>
public class Duenno
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    /// <summary>Telefono de 8 digitos, sin guiones ni espacios.</summary>
    public string Telefono { get; set; } = string.Empty;

    public virtual ICollection<Mascota> Mascotas { get; set; } = new List<Mascota>();
}
