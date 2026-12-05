using System.Text.RegularExpressions;
using AutoMapper;
using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Domain;
using MascotasCostaRica.Infrastructure.Repository;

namespace MascotasCostaRica.Application.Services;

public class DuennoServicio : IDuennoServicio
{
    private static readonly Regex FormatoTelefono = new(@"^\d{8}$", RegexOptions.Compiled);

    private readonly IDuennoRepository _duennoRepository;
    private readonly IMapper _mapper;

    public DuennoServicio(IDuennoRepository duennoRepository, IMapper mapper)
    {
        _duennoRepository = duennoRepository;
        _mapper = mapper;
    }

    public async Task<Respuesta<List<DuennoDto>>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var duennos = await _duennoRepository.GetAllAsync(cancellationToken);
        return new Respuesta<List<DuennoDto>> { Dato = _mapper.Map<List<DuennoDto>>(duennos) };
    }

    public async Task<Respuesta<DuennoDto>> ObtenerAsync(int id, CancellationToken cancellationToken = default)
    {
        var duenno = await _duennoRepository.GetByIdAsync(id, cancellationToken);

        if (duenno is null)
        {
            return new Respuesta<DuennoDto> { EsCorrecto = false, Codigo = 404, Mensaje = "No existe el dueño indicado." };
        }

        return new Respuesta<DuennoDto> { Dato = _mapper.Map<DuennoDto>(duenno) };
    }

    public async Task<Respuesta<DuennoDto>> CrearAsync(DuennoDto dto, CancellationToken cancellationToken = default)
    {
        var error = Validar(dto);
        if (error is not null)
        {
            return new Respuesta<DuennoDto> { EsCorrecto = false, Codigo = 400, Mensaje = error };
        }

        var duenno = _mapper.Map<Duenno>(dto);
        duenno.Id = 0; // El id lo asigna la base de datos: nunca se repite

        await _duennoRepository.CreateAsync(duenno, cancellationToken);

        return new Respuesta<DuennoDto> { Codigo = 201, Mensaje = "Dueño registrado correctamente.", Dato = _mapper.Map<DuennoDto>(duenno) };
    }

    public async Task<Respuesta<DuennoDto>> EditarAsync(int id, DuennoDto dto, CancellationToken cancellationToken = default)
    {
        var error = Validar(dto);
        if (error is not null)
        {
            return new Respuesta<DuennoDto> { EsCorrecto = false, Codigo = 400, Mensaje = error };
        }

        dto.Id = id;
        var actualizado = await _duennoRepository.UpdateAsync(_mapper.Map<Duenno>(dto), cancellationToken);

        if (!actualizado)
        {
            // Puede ser que no exista o que no hubo cambios: se distingue consultando
            var existe = await _duennoRepository.GetByIdAsync(id, cancellationToken);
            if (existe is null)
            {
                return new Respuesta<DuennoDto> { EsCorrecto = false, Codigo = 404, Mensaje = "No existe el dueño indicado." };
            }
        }

        return new Respuesta<DuennoDto> { Mensaje = "Dueño actualizado correctamente.", Dato = dto };
    }

    public async Task<Respuesta<bool>> EliminarAsync(int id, CancellationToken cancellationToken = default)
    {
        var duenno = await _duennoRepository.GetByIdAsync(id, cancellationToken);
        if (duenno is null)
        {
            return new Respuesta<bool> { EsCorrecto = false, Codigo = 404, Mensaje = "No existe el dueño indicado." };
        }

        if (await _duennoRepository.TieneMascotasAsync(id, cancellationToken))
        {
            return new Respuesta<bool> { EsCorrecto = false, Codigo = 409, Mensaje = "No se puede eliminar un dueño que todavia tiene mascotas registradas." };
        }

        var eliminado = await _duennoRepository.DeleteAsync(id, cancellationToken);
        return new Respuesta<bool> { Mensaje = "Dueño eliminado correctamente.", Dato = eliminado };
    }

    /// <summary>
    /// Valida las reglas del dueño que no dependen de la base de datos.
    /// </summary>
    /// <param name="dto">Dueño a validar.</param>
    /// <returns>Mensaje de error, o null si es valido.</returns>
    private static string? Validar(DuennoDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre))
        {
            return "El nombre es obligatorio.";
        }

        dto.Nombre = dto.Nombre.Trim();
        dto.Telefono = (dto.Telefono ?? string.Empty).Trim();

        if (!FormatoTelefono.IsMatch(dto.Telefono))
        {
            return "El telefono debe tener exactamente 8 digitos.";
        }

        return null;
    }
}
