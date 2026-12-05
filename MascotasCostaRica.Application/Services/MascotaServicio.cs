using AutoMapper;
using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Domain;
using MascotasCostaRica.Infrastructure.Repository;

namespace MascotasCostaRica.Application.Services;

public class MascotaServicio : IMascotaServicio
{
    private readonly IMascotaRepository _mascotaRepository;
    private readonly IDuennoRepository _duennoRepository;
    private readonly IMapper _mapper;

    public MascotaServicio(IMascotaRepository mascotaRepository, IDuennoRepository duennoRepository, IMapper mapper)
    {
        _mascotaRepository = mascotaRepository;
        _duennoRepository = duennoRepository;
        _mapper = mapper;
    }

    public async Task<Respuesta<List<MascotaDto>>> ListarAsync(int? duennoId = null, CancellationToken cancellationToken = default)
    {
        var mascotas = duennoId.HasValue
            ? await _mascotaRepository.GetByDuennoAsync(duennoId.Value, cancellationToken)
            : await _mascotaRepository.GetAllAsync(cancellationToken);

        return new Respuesta<List<MascotaDto>> { Dato = _mapper.Map<List<MascotaDto>>(mascotas) };
    }

    public async Task<Respuesta<MascotaDto>> ObtenerAsync(int id, CancellationToken cancellationToken = default)
    {
        var mascota = await _mascotaRepository.GetByIdAsync(id, cancellationToken);

        if (mascota is null)
        {
            return new Respuesta<MascotaDto> { EsCorrecto = false, Codigo = 404, Mensaje = "No existe la mascota indicada." };
        }

        return new Respuesta<MascotaDto> { Dato = _mapper.Map<MascotaDto>(mascota) };
    }

    public async Task<Respuesta<MascotaDto>> CrearAsync(MascotaDto dto, CancellationToken cancellationToken = default)
    {
        var error = await ValidarAsync(dto, cancellationToken);
        if (error is not null)
        {
            return error;
        }

        var mascota = _mapper.Map<Mascota>(dto);
        mascota.Id = 0; // El id lo asigna la base de datos: nunca se repite

        await _mascotaRepository.CreateAsync(mascota, cancellationToken);

        return new Respuesta<MascotaDto> { Codigo = 201, Mensaje = "Mascota registrada correctamente.", Dato = _mapper.Map<MascotaDto>(mascota) };
    }

    public async Task<Respuesta<MascotaDto>> EditarAsync(int id, MascotaDto dto, CancellationToken cancellationToken = default)
    {
        var error = await ValidarAsync(dto, cancellationToken);
        if (error is not null)
        {
            return error;
        }

        dto.Id = id;
        var actualizado = await _mascotaRepository.UpdateAsync(_mapper.Map<Mascota>(dto), cancellationToken);

        if (!actualizado && await _mascotaRepository.GetByIdAsync(id, cancellationToken) is null)
        {
            return new Respuesta<MascotaDto> { EsCorrecto = false, Codigo = 404, Mensaje = "No existe la mascota indicada." };
        }

        return new Respuesta<MascotaDto> { Mensaje = "Mascota actualizada correctamente.", Dato = dto };
    }

    public async Task<Respuesta<bool>> EliminarAsync(int id, CancellationToken cancellationToken = default)
    {
        if (await _mascotaRepository.GetByIdAsync(id, cancellationToken) is null)
        {
            return new Respuesta<bool> { EsCorrecto = false, Codigo = 404, Mensaje = "No existe la mascota indicada." };
        }

        if (await _mascotaRepository.TieneCitasAsync(id, cancellationToken))
        {
            return new Respuesta<bool> { EsCorrecto = false, Codigo = 409, Mensaje = "No se puede eliminar una mascota que tiene historial de citas." };
        }

        var eliminado = await _mascotaRepository.DeleteAsync(id, cancellationToken);
        return new Respuesta<bool> { Mensaje = "Mascota eliminada correctamente.", Dato = eliminado };
    }

    /// <summary>
    /// Valida nombre, especie, edad no negativa y que el dueño exista.
    /// </summary>
    /// <param name="dto">Mascota a validar.</param>
    /// <param name="cancellationToken">Token para cancelar la consulta.</param>
    /// <returns>Respuesta de error, o null si es valida.</returns>
    private async Task<Respuesta<MascotaDto>?> ValidarAsync(MascotaDto dto, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre) || string.IsNullOrWhiteSpace(dto.Especie))
        {
            return Error(400, "El nombre y la especie son obligatorios.");
        }

        if (dto.Edad < 0)
        {
            return Error(400, "La edad debe ser mayor o igual a 0.");
        }

        dto.Nombre = dto.Nombre.Trim();
        dto.Especie = dto.Especie.Trim();

        if (await _duennoRepository.GetByIdAsync(dto.DuennoId, cancellationToken) is null)
        {
            return Error(400, "El dueño indicado no existe.");
        }

        return null;
    }

    private static Respuesta<MascotaDto> Error(int codigo, string mensaje)
    {
        return new Respuesta<MascotaDto> { EsCorrecto = false, Codigo = codigo, Mensaje = mensaje };
    }
}
