using Microsoft.AspNetCore.Mvc;
using Vidauniversitaria.Api.DTOs.Lecciones;
using Vidauniversitaria.Api.Services.Lecciones;

namespace Vidauniversitaria.Api.Controllers.Lecciones;

/// <summary>
/// Expone las operaciones HTTP para gestionar lecciones.
/// </summary>
[ApiController]
[Route("api/lecciones")]
public sealed class LeccionesController : ControllerBase
{
    private readonly ILeccionService _leccionService;

    public LeccionesController(ILeccionService leccionService)
    {
        _leccionService = leccionService;
    }

    /// <summary>
    /// Obtiene todas las lecciones.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<LeccionRespuestaDto>>> Consultar(
        CancellationToken cancellationToken)
    {
        var lista = await _leccionService.ConsultarAsync(cancellationToken);
        return Ok(lista);
    }

    /// <summary>
    /// Obtiene una lección por su identificador.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpGet("{idLeccion:int}")]
    public async Task<ActionResult<LeccionRespuestaDto>> ConsultarPorId(
        int idLeccion,
        CancellationToken cancellationToken)
    {
        var leccion = await _leccionService.ConsultarPorIdAsync(
            idLeccion,
            cancellationToken);

        return Ok(leccion);
    }

    /// <summary>
    /// Crea una lección.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Crear(
        LeccionCrearDto leccion,
        CancellationToken cancellationToken)
    {
        var idLeccion = await _leccionService.CrearAsync(
            leccion,
            cancellationToken);

        return CreatedAtAction(
            nameof(ConsultarPorId),
            new { idLeccion },
            new { idLeccion });
    }

    /// <summary>
    /// Actualiza una lección existente.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpPut("{idLeccion:int}")]
    public async Task<IActionResult> Actualizar(
        int idLeccion,
        LeccionActualizarDto leccion,
        CancellationToken cancellationToken)
    {
        await _leccionService.ActualizarAsync(
            idLeccion,
            leccion,
            cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Elimina una lección (puede fallar si tiene reseñas relacionadas).
    /// </summary>
    [ProducesResponseType(404)]
    [HttpDelete("{idLeccion:int}")]
    public async Task<IActionResult> Eliminar(
        int idLeccion,
        CancellationToken cancellationToken)
    {
        await _leccionService.EliminarAsync(idLeccion, cancellationToken);
        return NoContent();
    }
}