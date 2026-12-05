using MascotasCostaRica.Application.Dtos;

namespace MascotasCostaRica.Application.Services;

public interface ICitaServicio
{
    /// <summary>Lista las citas futuras (desde ahora) ordenadas por fecha.</summary>
    Task<Respuesta<List<CitaDto>>> ListarFuturasAsync(CancellationToken cancellationToken = default);

    /// <summary>Historial de citas de una mascota; 404 si la mascota no existe.</summary>
    Task<Respuesta<List<CitaDto>>> ListarPorMascotaAsync(int mascotaId, CancellationToken cancellationToken = default);

    /// <summary>Agenda una cita: la fecha debe ser futura y la mascota no puede tener otra a la misma fecha y hora (409).</summary>
    Task<Respuesta<CitaDto>> AgendarAsync(CitaDto dto, CancellationToken cancellationToken = default);
}
