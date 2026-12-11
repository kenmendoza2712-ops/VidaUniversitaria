using Microsoft.AspNetCore.Mvc;
using Vidauniversitaria.Api.DTOs.Sedes;
using Vidauniversitaria.Api.Services.Sedes;

namespace Vidauniversitaria.Api.Controllers.Sedes;

/// <summary>
/// Expone las operaciones HTTP para gestionar sedes.
/// </summary>
[ApiController]
[Route("api/sedes")]
public sealed class SedesController : ControllerBase
{
    private readonly ISedeService _sedeService;

    public SedesController(ISedeService sedeService)
    {
        _sedeService = sedeService;
    }

    /// <summary>
    /// Obtiene todas las sedes.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<SedeRespuestaDto>>> Consultar(
        CancellationToken cancellationToken)
    {
        var sedes = await _sedeService.ConsultarAsync(cancellationToken);
        return Ok(sedes);
    }

    /// <summary>
    /// Obtiene una sede por su identificador.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpGet("{idSede:int}")]
    public async Task<ActionResult<SedeRespuestaDto>> ConsultarPorId(
        int idSede,
        CancellationToken cancellationToken)
    {
        var sede = await _sedeService.ConsultarPorIdAsync(
            idSede,
            cancellationToken);

        return Ok(sede);
    }

    /// <summary>
    /// Crea una sede.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Crear(
        SedeCrearDto sede,
        CancellationToken cancellationToken)
    {
        var idSede = await _sedeService.CrearAsync(
            sede,
            cancellationToken);

        return CreatedAtAction(
            nameof(ConsultarPorId),
            new { idSede },
            new { idSede });
    }

    /// <summary>
    /// Actualiza una sede existente.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpPut("{idSede:int}")]
    public async Task<IActionResult> Actualizar(
        int idSede,
        SedeActualizarDto sede,
        CancellationToken cancellationToken)
    {
        await _sedeService.ActualizarAsync(
            idSede,
            sede,
            cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Elimina una sede por su identificador.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpDelete("{idSede:int}")]
    public async Task<IActionResult> Eliminar(
        int idSede,
        CancellationToken cancellationToken)
    {
        await _sedeService.EliminarAsync(idSede, cancellationToken);
        return NoContent();
    }
}