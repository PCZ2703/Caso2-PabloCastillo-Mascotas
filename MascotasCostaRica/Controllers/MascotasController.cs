using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Services;

namespace MascotasCostaRica.Controllers;

public class MascotasController : Controller
{
    private readonly IVeterinariaApi _api;

    public MascotasController(IVeterinariaApi api)
    {
        _api = api;
    }

    /// <summary>Lista las mascotas; con ?duennoId= solo las de ese duenno.</summary>
    public async Task<IActionResult> Index(int? duennoId, CancellationToken cancellationToken)
    {
        var respuesta = await _api.ListarMascotasAsync(duennoId, cancellationToken);
        if (!respuesta.EsCorrecto)
        {
            ViewBag.Error = respuesta.Mensaje;
        }

        await CargarDuennosAsync(duennoId, cancellationToken);
        ViewBag.DuennoId = duennoId;
        return View(respuesta.Dato ?? new List<MascotaDto>());
    }

    public async Task<IActionResult> Crear(int? duennoId, CancellationToken cancellationToken)
    {
        await CargarDuennosAsync(duennoId, cancellationToken);
        return View(new MascotaDto { DuennoId = duennoId ?? 0 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(MascotaDto dto, CancellationToken cancellationToken)
    {
        if (ModelState.IsValid)
        {
            var respuesta = await _api.CrearMascotaAsync(dto, cancellationToken);
            if (respuesta.EsCorrecto)
            {
                TempData["Ok"] = respuesta.Mensaje;
                return RedirectToAction(nameof(Index), new { duennoId = dto.DuennoId });
            }

            ModelState.AddModelError(string.Empty, respuesta.Mensaje);
        }

        await CargarDuennosAsync(dto.DuennoId, cancellationToken);
        return View(dto);
    }

    public async Task<IActionResult> Editar(int id, CancellationToken cancellationToken)
    {
        var respuesta = await _api.ObtenerMascotaAsync(id, cancellationToken);
        if (!respuesta.EsCorrecto || respuesta.Dato is null)
        {
            TempData["Error"] = respuesta.Mensaje;
            return RedirectToAction(nameof(Index));
        }

        await CargarDuennosAsync(respuesta.Dato.DuennoId, cancellationToken);
        return View(respuesta.Dato);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, MascotaDto dto, CancellationToken cancellationToken)
    {
        if (ModelState.IsValid)
        {
            var respuesta = await _api.EditarMascotaAsync(id, dto, cancellationToken);
            if (respuesta.EsCorrecto)
            {
                TempData["Ok"] = respuesta.Mensaje;
                return RedirectToAction(nameof(Index), new { duennoId = dto.DuennoId });
            }

            ModelState.AddModelError(string.Empty, respuesta.Mensaje);
        }

        await CargarDuennosAsync(dto.DuennoId, cancellationToken);
        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(int id, int? duennoId, CancellationToken cancellationToken)
    {
        var respuesta = await _api.EliminarMascotaAsync(id, cancellationToken);
        TempData[respuesta.EsCorrecto ? "Ok" : "Error"] = respuesta.Mensaje;
        return RedirectToAction(nameof(Index), new { duennoId });
    }

    /// <summary>
    /// Llena la lista desplegable de dueños para los formularios y el filtro.
    /// </summary>
    /// <param name="seleccionado">Id del dueño seleccionado, si hay.</param>
    /// <param name="cancellationToken">Token para cancelar la consulta.</param>
    private async Task CargarDuennosAsync(int? seleccionado, CancellationToken cancellationToken)
    {
        var duennos = await _api.ListarDuennosAsync(cancellationToken);
        ViewBag.Duennos = new SelectList(duennos.Dato ?? new List<DuennoDto>(), nameof(DuennoDto.Id), nameof(DuennoDto.Nombre), seleccionado);
    }
}
