using MascotasCostaRica.Application.Dtos;

namespace MascotasCostaRica.Application.Services;

public interface IDuennoServicio
{
    /// <summary>Lista todos los dueños ordenados por nombre.</summary>
    Task<Respuesta<List<DuennoDto>>> ListarAsync(CancellationToken cancellationToken = default);

    /// <summary>Obtiene un dueño por su id; 404 si no existe.</summary>
    Task<Respuesta<DuennoDto>> ObtenerAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Registra un dueño nuevo validando nombre y telefono de 8 digitos.</summary>
    Task<Respuesta<DuennoDto>> CrearAsync(DuennoDto dto, CancellationToken cancellationToken = default);

    /// <summary>Actualiza nombre y telefono de un dueño existente.</summary>
    Task<Respuesta<DuennoDto>> EditarAsync(int id, DuennoDto dto, CancellationToken cancellationToken = default);

    /// <summary>Elimina un dueño solo si ya no tiene mascotas registradas (409 si tiene).</summary>
    Task<Respuesta<bool>> EliminarAsync(int id, CancellationToken cancellationToken = default);
}
