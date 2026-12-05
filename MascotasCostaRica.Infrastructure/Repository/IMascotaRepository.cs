using MascotasCostaRica.Domain;

namespace MascotasCostaRica.Infrastructure.Repository;

public interface IMascotaRepository : IRepository<Mascota>
{
    /// <summary>
    /// Obtiene las mascotas de un duenno.
    /// </summary>
    /// <param name="duennoId">Id del duenno.</param>
    /// <param name="cancellationToken">Token para cancelar la consulta.</param>
    /// <returns>Mascotas del dueño ordenadas por nombre.</returns>
    Task<List<Mascota>> GetByDuennoAsync(int duennoId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Indica si la mascota tiene citas registradas (historial medico).
    /// </summary>
    /// <param name="mascotaId">Id de la mascota.</param>
    /// <param name="cancellationToken">Token para cancelar la consulta.</param>
    /// <returns>true si tiene al menos una cita.</returns>
    Task<bool> TieneCitasAsync(int mascotaId, CancellationToken cancellationToken = default);
}
