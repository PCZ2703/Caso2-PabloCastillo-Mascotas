using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Services;

namespace MascotasCostaRica.Controllers;

public class CitasController : Controller
{
    private readonly IVeterinariaApi _api;

    public CitasController(IVeterinariaApi api)
    {
        _api = api;
    }

    /// <summary>Citas futuras ordenadas por fecha.</summary>
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var respuesta = await _api.ListarCitasFuturasAsync(cancellationToken);
        if (!respuesta.EsCorrecto)
        {
            ViewBag.Error = respuesta.Mensaje;
        }

        return View(respuesta.Dato ?? new List<CitaDto>());
    }

    public async Task<IActionResult> Agendar(int? mascotaId, CancellationToken cancellationToken)
    {
        await CargarMascotasAsync(mascotaId, cancellationToken);
        return View(new CitaDto { MascotaId = mascotaId ?? 0 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Agendar(CitaDto dto, CancellationToken cancellationToken)
    {
        if (ModelState.IsValid)
        {
            var respuesta = await _api.AgendarCitaAsync(dto, cancellationToken);
            if (respuesta.EsCorrecto)
            {
                TempData["Ok"] = respuesta.Mensaje;
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, respuesta.Mensaje);
        }

        await CargarMascotasAsync(dto.MascotaId, cancellationToken);
        return View(dto);
    }

    /// <summary>Historial de citas de una mascota.</summary>
    public async Task<IActionResult> Historial(int id, CancellationToken cancellationToken)
    {
        var mascota = await _api.ObtenerMascotaAsync(id, cancellationToken);
        if (!mascota.EsCorrecto || mascota.Dato is null)
        {
            TempData["Error"] = mascota.Mensaje;
            return RedirectToAction("Index", "Mascotas");
        }

        var historial = await _api.ListarHistorialAsync(id, cancellationToken);
        ViewBag.Mascota = mascota.Dato;
        return View(historial.Dato ?? new List<CitaDto>());
    }

    /// <summary>
    /// Llena la lista desplegable de mascotas con el formato "Mascota (Dueño)".
    /// </summary>
    /// <param name="seleccionada">Id de la mascota seleccionada, si hay.</param>
    /// <param name="cancellationToken">Token para cancelar la consulta.</param>
    private async Task CargarMascotasAsync(int? seleccionada, CancellationToken cancellationToken)
    {
        var mascotas = await _api.ListarMascotasAsync(null, cancellationToken);
        var opciones = (mascotas.Dato ?? new List<MascotaDto>())
            .Select(m => new { m.Id, Texto = $"{m.Nombre} ({m.Especie}) - {m.NombreDuenno}" });

        ViewBag.Mascotas = new SelectList(opciones, "Id", "Texto", seleccionada);
    }
}
