using MascotasCostaRica.Domain;

namespace MascotasCostaRica.Infrastructure.Repository;

public interface IDuennoRepository : IRepository<Duenno>
{
    /// <summary>
    /// Indica si el dueño tiene al menos una mascota registrada.
    /// </summary>
    /// <param name="duennoId">Id del duenno.</param>
    /// <param name="cancellationToken">Token para cancelar la consulta.</param>
    /// <returns>true si tiene mascotas.</returns>
    Task<bool> TieneMascotasAsync(int duennoId, CancellationToken cancellationToken = default);
}
