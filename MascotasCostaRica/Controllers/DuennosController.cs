using Microsoft.AspNetCore.Mvc;
using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Services;

namespace MascotasCostaRica.Controllers;

public class DuennosController : Controller
{
    private readonly IVeterinariaApi _api;

    public DuennosController(IVeterinariaApi api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var respuesta = await _api.ListarDuennosAsync(cancellationToken);
        if (!respuesta.EsCorrecto)
        {
            ViewBag.Error = respuesta.Mensaje;
        }

        return View(respuesta.Dato ?? new List<DuennoDto>());
    }

    public IActionResult Crear() => View(new DuennoDto());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(DuennoDto dto, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(dto);
        }

        var respuesta = await _api.CrearDuennoAsync(dto, cancellationToken);
        if (!respuesta.EsCorrecto)
        {
            ModelState.AddModelError(string.Empty, respuesta.Mensaje);
            return View(dto);
        }

        TempData["Ok"] = respuesta.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Editar(int id, CancellationToken cancellationToken)
    {
        var respuesta = await _api.ObtenerDuennoAsync(id, cancellationToken);
        if (!respuesta.EsCorrecto || respuesta.Dato is null)
        {
            TempData["Error"] = respuesta.Mensaje;
            return RedirectToAction(nameof(Index));
        }

        return View(respuesta.Dato);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, DuennoDto dto, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(dto);
        }

        var respuesta = await _api.EditarDuennoAsync(id, dto, cancellationToken);
        if (!respuesta.EsCorrecto)
        {
            ModelState.AddModelError(string.Empty, respuesta.Mensaje);
            return View(dto);
        }

        TempData["Ok"] = respuesta.Mensaje;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(int id, CancellationToken cancellationToken)
    {
        var respuesta = await _api.EliminarDuennoAsync(id, cancellationToken);
        TempData[respuesta.EsCorrecto ? "Ok" : "Error"] = respuesta.Mensaje;
        return RedirectToAction(nameof(Index));
    }
}
