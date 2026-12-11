using Microsoft.AspNetCore.Mvc;
using Vidauniversitaria.Api.DTOs.Suscripciones;
using Vidauniversitaria.Api.Services.Suscripciones;

namespace Vidauniversitaria.Api.Controllers.Suscripciones;

/// <summary>
/// Expone las operaciones HTTP para gestionar suscripciones.
/// </summary>
[ApiController]
[Route("api/suscripciones")]
public sealed class SuscripcionesController : ControllerBase
{
    private readonly ISuscripcionService _suscripcionService;

    public SuscripcionesController(ISuscripcionService suscripcionService)
    {
        _suscripcionService = suscripcionService;
    }

    /// <summary>
    /// Obtiene todas las suscripciones.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<SuscripcionRespuestaDto>>> Consultar(
        CancellationToken cancellationToken)
    {
        var suscripciones = await _suscripcionService.ConsultarAsync(
            cancellationToken);

        return Ok(suscripciones);
    }

    /// <summary>
    /// Obtiene una suscripción por su identificador.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpGet("{idSuscripcion:int}")]
    public async Task<ActionResult<SuscripcionRespuestaDto>> ConsultarPorId(
        int idSuscripcion,
        CancellationToken cancellationToken)
    {
        var suscripcion = await _suscripcionService.ConsultarPorIdAsync(
            idSuscripcion,
            cancellationToken);

        return Ok(suscripcion);
    }

    /// <summary>
    /// Crea una suscripción.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Crear(
        SuscripcionCrearDto suscripcion,
        CancellationToken cancellationToken)
    {
        var idSuscripcion = await _suscripcionService.CrearAsync(
            suscripcion,
            cancellationToken);

        return CreatedAtAction(
            nameof(ConsultarPorId),
            new { idSuscripcion },
            new { idSuscripcion });
    }

    /// <summary>
    /// Actualiza una suscripción existente.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpPut("{idSuscripcion:int}")]
    public async Task<IActionResult> Actualizar(
        int idSuscripcion,
        SuscripcionActualizarDto suscripcion,
        CancellationToken cancellationToken)
    {
        await _suscripcionService.ActualizarAsync(
            idSuscripcion,
            suscripcion,
            cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Elimina una suscripción por su identificador.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpDelete("{idSuscripcion:int}")]
    public async Task<IActionResult> Eliminar(
        int idSuscripcion,
        CancellationToken cancellationToken)
    {
        await _suscripcionService.EliminarAsync(
            idSuscripcion,
            cancellationToken);

        return NoContent();
    }
}