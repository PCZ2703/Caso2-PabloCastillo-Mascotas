using MascotasCostaRica.Domain;

namespace MascotasCostaRica.Infrastructure.Repository;

public interface ICitaRepository : IRepository<Cita>
{
    /// <summary>
    /// Obtiene las citas con fecha igual o posterior a la indicada, de la mas proxima a la mas lejana.
    /// </summary>
    /// <param name="desde">Fecha y hora a partir de la cual se buscan citas.</param>
    /// <param name="cancellationToken">Token para cancelar la consulta.</param>
    /// <returns>Citas futuras ordenadas por fecha.</returns>
    Task<List<Cita>> GetFuturasAsync(DateTime desde, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene el historial de citas de una mascota, de la mas reciente a la mas antigua.
    /// </summary>
    /// <param name="mascotaId">Id de la mascota.</param>
    /// <param name="cancellationToken">Token para cancelar la consulta.</param>
    /// <returns>Citas de la mascota.</returns>
    Task<List<Cita>> GetByMascotaAsync(int mascotaId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Indica si la mascota ya tiene una cita a esa fecha y hora exactas.
    /// </summary>
    /// <param name="mascotaId">Id de la mascota.</param>
    /// <param name="fecha">Fecha y hora de la cita.</param>
    /// <param name="citaIdExcluida">Id de una cita que se ignora (para editar); 0 si no aplica.</param>
    /// <param name="cancellationToken">Token para cancelar la consulta.</param>
    /// <returns>true si existe otra cita igual.</returns>
    Task<bool> ExisteCitaAsync(int mascotaId, DateTime fecha, int citaIdExcluida = 0, CancellationToken cancellationToken = default);
}
