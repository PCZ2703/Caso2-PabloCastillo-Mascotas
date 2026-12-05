using Microsoft.AspNetCore.Mvc;
using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Application.Services;

namespace MascotasCostaRica.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CitasController : RespuestaControllerBase
{
    private readonly ICitaServicio _servicio;

    public CitasController(ICitaServicio servicio)
    {
        _servicio = servicio;
    }

    /// <summary>Citas futuras ordenadas por fecha.</summary>
    [HttpGet("futuras")]
    public async Task<IActionResult> GetFuturas(CancellationToken cancellationToken)
        => Responder(await _servicio.ListarFuturasAsync(cancellationToken));

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CitaDto dto, CancellationToken cancellationToken)
        => Responder(await _servicio.AgendarAsync(dto, cancellationToken));
}
