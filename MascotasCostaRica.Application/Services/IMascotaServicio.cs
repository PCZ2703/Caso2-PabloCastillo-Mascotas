using MascotasCostaRica.Application.Dtos;

namespace MascotasCostaRica.Application.Services;

public interface IMascotaServicio
{
    /// <summary>Lista las mascotas; si se indica duennoId, solo las de ese duenno.</summary>
    Task<Respuesta<List<MascotaDto>>> ListarAsync(int? duennoId = null, CancellationToken cancellationToken = default);

    /// <summary>Obtiene una mascota por su id; 404 si no existe.</summary>
    Task<Respuesta<MascotaDto>> ObtenerAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Registra una mascota validando que la edad sea &gt;= 0 y que el dueño exista.</summary>
    Task<Respuesta<MascotaDto>> CrearAsync(MascotaDto dto, CancellationToken cancellationToken = default);

    /// <summary>Actualiza una mascota existente.</summary>
    Task<Respuesta<MascotaDto>> EditarAsync(int id, MascotaDto dto, CancellationToken cancellationToken = default);

    /// <summary>Elimina una mascota que no tenga historial de citas (409 si lo tiene).</summary>
    Task<Respuesta<bool>> EliminarAsync(int id, CancellationToken cancellationToken = default);
}
