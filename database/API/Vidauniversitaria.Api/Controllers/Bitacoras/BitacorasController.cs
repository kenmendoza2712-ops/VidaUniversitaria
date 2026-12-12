using Microsoft.AspNetCore.Mvc;
using Vidauniversitaria.Api.DTOs.Bitacoras;
using Vidauniversitaria.Api.Services.Bitacoras;

namespace Vidauniversitaria.Api.Controllers.Bitacoras;

/// <summary>
/// Expone las operaciones HTTP para gestionar la bitácora.
/// </summary>
[ApiController]
[Route("api/bitacoras")]
public sealed class BitacorasController : ControllerBase
{
    private readonly IBitacoraService _service;

    public BitacorasController(IBitacoraService service)
    {
        _service = service;
    }

    /// <summary>
    /// Obtiene todas las entradas de bitácora.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<BitacoraRespuestaDto>>> Consultar(
        CancellationToken cancellationToken)
    {
        return Ok(await _service.ConsultarAsync(cancellationToken));
    }

    /// <summary>
    /// Obtiene una entrada por su identificador.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpGet("{idBitacora:int}")]
    public async Task<ActionResult<BitacoraRespuestaDto>> ConsultarPorId(
        int idBitacora,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.ConsultarPorIdAsync(idBitacora, cancellationToken));
    }

    /// <summary>
    /// Crea una entrada de bitácora.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Crear(
        BitacoraCrearDto bitacora,
        CancellationToken cancellationToken)
    {
        var idBitacora = await _service.CrearAsync(bitacora, cancellationToken);
        return CreatedAtAction(nameof(ConsultarPorId), new { idBitacora }, new { idBitacora });
    }

    /// <summary>
    /// Actualiza una entrada existente.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpPut("{idBitacora:int}")]
    public async Task<IActionResult> Actualizar(
        int idBitacora,
        BitacoraActualizarDto bitacora,
        CancellationToken cancellationToken)
    {
        await _service.ActualizarAsync(idBitacora, bitacora, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Elimina una entrada de bitácora.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpDelete("{idBitacora:int}")]
    public async Task<IActionResult> Eliminar(
        int idBitacora,
        CancellationToken cancellationToken)
    {
        await _service.EliminarAsync(idBitacora, cancellationToken);
        return NoContent();
    }
}
