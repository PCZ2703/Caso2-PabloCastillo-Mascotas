using MascotasCostaRica.Application.Dtos;

namespace MascotasCostaRica.Services;

/// <summary>
/// Cliente de la API REST de la veterinaria. Todos los metodos devuelven la Respuesta de la API;
/// si la API no esta disponible devuelven una Respuesta de error (codigo 503) en lugar de lanzar excepcion.
/// </summary>
public interface IVeterinariaApi
{
    Task<Respuesta<List<DuennoDto>>> ListarDuennosAsync(CancellationToken cancellationToken = default);

    Task<Respuesta<DuennoDto>> ObtenerDuennoAsync(int id, CancellationToken cancellationToken = default);

    Task<Respuesta<DuennoDto>> CrearDuennoAsync(DuennoDto dto, CancellationToken cancellationToken = default);

    Task<Respuesta<DuennoDto>> EditarDuennoAsync(int id, DuennoDto dto, CancellationToken cancellationToken = default);

    Task<Respuesta<bool>> EliminarDuennoAsync(int id, CancellationToken cancellationToken = default);

    Task<Respuesta<List<MascotaDto>>> ListarMascotasAsync(int? duennoId = null, CancellationToken cancellationToken = default);

    Task<Respuesta<MascotaDto>> ObtenerMascotaAsync(int id, CancellationToken cancellationToken = default);

    Task<Respuesta<MascotaDto>> CrearMascotaAsync(MascotaDto dto, CancellationToken cancellationToken = default);

    Task<Respuesta<MascotaDto>> EditarMascotaAsync(int id, MascotaDto dto, CancellationToken cancellationToken = default);

    Task<Respuesta<bool>> EliminarMascotaAsync(int id, CancellationToken cancellationToken = default);

    Task<Respuesta<List<CitaDto>>> ListarCitasFuturasAsync(CancellationToken cancellationToken = default);

    Task<Respuesta<List<CitaDto>>> ListarHistorialAsync(int mascotaId, CancellationToken cancellationToken = default);

    Task<Respuesta<CitaDto>> AgendarCitaAsync(CitaDto dto, CancellationToken cancellationToken = default);
}
