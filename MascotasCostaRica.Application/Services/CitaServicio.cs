using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Domain;
using MascotasCostaRica.Infrastructure.Repository;

namespace MascotasCostaRica.Application.Services;

public class CitaServicio : ICitaServicio
{
    private readonly ICitaRepository _citaRepository;
    private readonly IMascotaRepository _mascotaRepository;
    private readonly IMapper _mapper;
    private readonly TimeProvider _reloj;

    public CitaServicio(ICitaRepository citaRepository, IMascotaRepository mascotaRepository, IMapper mapper, TimeProvider reloj)
    {
        _citaRepository = citaRepository;
        _mascotaRepository = mascotaRepository;
        _mapper = mapper;
        _reloj = reloj;
    }

    public async Task<Respuesta<List<CitaDto>>> ListarFuturasAsync(CancellationToken cancellationToken = default)
    {
        var ahora = _reloj.GetLocalNow().DateTime;
        var citas = await _citaRepository.GetFuturasAsync(ahora, cancellationToken);
        return new Respuesta<List<CitaDto>> { Dato = _mapper.Map<List<CitaDto>>(citas) };
    }

    public async Task<Respuesta<List<CitaDto>>> ListarPorMascotaAsync(int mascotaId, CancellationToken cancellationToken = default)
    {
        if (await _mascotaRepository.GetByIdAsync(mascotaId, cancellationToken) is null)
        {
            return new Respuesta<List<CitaDto>> { EsCorrecto = false, Codigo = 404, Mensaje = "No existe la mascota indicada." };
        }

        var citas = await _citaRepository.GetByMascotaAsync(mascotaId, cancellationToken);
        return new Respuesta<List<CitaDto>> { Dato = _mapper.Map<List<CitaDto>>(citas) };
    }

    public async Task<Respuesta<CitaDto>> AgendarAsync(CitaDto dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Motivo))
        {
            return Error(400, "El motivo es obligatorio.");
        }

        // La columna guarda hasta el minuto, asi dos citas "iguales" se comparan sin segundos
        var fecha = new DateTime(dto.Fecha.Year, dto.Fecha.Month, dto.Fecha.Day, dto.Fecha.Hour, dto.Fecha.Minute, 0);

        if (fecha < _reloj.GetLocalNow().DateTime)
        {
            return Error(400, "La fecha de la cita debe ser futura.");
        }

        if (await _mascotaRepository.GetByIdAsync(dto.MascotaId, cancellationToken) is null)
        {
            return Error(400, "La mascota indicada no existe.");
        }

        if (await _citaRepository.ExisteCitaAsync(dto.MascotaId, fecha, cancellationToken: cancellationToken))
        {
            return Error(409, "La mascota ya tiene una cita a esa fecha y hora.");
        }

        var cita = _mapper.Map<Cita>(dto);
        cita.Id = 0; // El id lo asigna la base de datos: nunca se repite
        cita.Fecha = fecha;
        cita.Motivo = dto.Motivo.Trim();

        try
        {
            await _citaRepository.CreateAsync(cita, cancellationToken);
        }
        catch (DbUpdateException)
        {
            // Dos solicitudes simultaneas: el indice unico de la BD es la ultima defensa
            return Error(409, "La mascota ya tiene una cita a esa fecha y hora.");
        }

        return new Respuesta<CitaDto> { Codigo = 201, Mensaje = "Cita agendada correctamente.", Dato = _mapper.Map<CitaDto>(cita) };
    }

    private static Respuesta<CitaDto> Error(int codigo, string mensaje)
    {
        return new Respuesta<CitaDto> { EsCorrecto = false, Codigo = codigo, Mensaje = mensaje };
    }
}
