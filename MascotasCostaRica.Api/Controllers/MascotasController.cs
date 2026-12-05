using Microsoft.AspNetCore.Mvc;
using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Application.Services;

namespace MascotasCostaRica.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MascotasController : RespuestaControllerBase
{
    private readonly IMascotaServicio _servicio;
    private readonly ICitaServicio _citaServicio;

    public MascotasController(IMascotaServicio servicio, ICitaServicio citaServicio)
    {
        _servicio = servicio;
        _citaServicio = citaServicio;
    }

    /// <summary>Lista las mascotas; con ?duennoId=1 solo las de ese duenno.</summary>
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] int? duennoId, CancellationToken cancellationToken)
        => Responder(await _servicio.ListarAsync(duennoId, cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken)
        => Responder(await _servicio.ObtenerAsync(id, cancellationToken));

    /// <summary>Historial de citas de la mascota.</summary>
    [HttpGet("{id:int}/citas")]
    public async Task<IActionResult> GetHistorial(int id, CancellationToken cancellationToken)
        => Responder(await _citaServicio.ListarPorMascotaAsync(id, cancellationToken));

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] MascotaDto dto, CancellationToken cancellationToken)
        => Responder(await _servicio.CrearAsync(dto, cancellationToken));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] MascotaDto dto, CancellationToken cancellationToken)
        => Responder(await _servicio.EditarAsync(id, dto, cancellationToken));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        => Responder(await _servicio.EliminarAsync(id, cancellationToken));
}
