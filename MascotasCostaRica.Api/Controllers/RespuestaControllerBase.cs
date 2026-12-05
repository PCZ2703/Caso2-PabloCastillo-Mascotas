using Microsoft.AspNetCore.Mvc;
using MascotasCostaRica.Application.Dtos;

namespace MascotasCostaRica.Api.Controllers;

/// <summary>
/// Base de los controladores: convierte la Respuesta de los servicios en la respuesta HTTP.
/// </summary>
public abstract class RespuestaControllerBase : ControllerBase
{
    /// <summary>
    /// Devuelve la Respuesta completa con el codigo HTTP que indica el servicio (200, 201, 400, 404, 409).
    /// </summary>
    /// <typeparam name="T">Tipo del dato.</typeparam>
    /// <param name="respuesta">Respuesta del servicio.</param>
    /// <returns>Resultado HTTP con la Respuesta en el cuerpo.</returns>
    protected ObjectResult Responder<T>(Respuesta<T> respuesta)
    {
        return StatusCode(respuesta.Codigo, respuesta);
    }
}
