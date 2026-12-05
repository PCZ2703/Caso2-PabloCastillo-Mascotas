using Microsoft.AspNetCore.Mvc;
using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Application.Services;

namespace MascotasCostaRica.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DuennosController : RespuestaControllerBase
{
    private readonly IDuennoServicio _servicio;

    public DuennosController(IDuennoServicio servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
        => Responder(await _servicio.ListarAsync(cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken)
        => Responder(await _servicio.ObtenerAsync(id, cancellationToken));

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] DuennoDto dto, CancellationToken cancellationToken)
        => Responder(await _servicio.CrearAsync(dto, cancellationToken));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] DuennoDto dto, CancellationToken cancellationToken)
        => Responder(await _servicio.EditarAsync(id, dto, cancellationToken));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        => Responder(await _servicio.EliminarAsync(id, cancellationToken));
}
