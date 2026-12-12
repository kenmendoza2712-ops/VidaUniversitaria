using Microsoft.AspNetCore.Mvc;
using Vidauniversitaria.Api.DTOs.Evaluaciones;
using Vidauniversitaria.Api.Services.Evaluaciones;

namespace Vidauniversitaria.Api.Controllers.Evaluaciones;

/// <summary>
/// Expone las operaciones HTTP para gestionar evaluaciones.
/// </summary>
[ApiController]
[Route("api/evaluaciones")]
public sealed class EvaluacionesController : ControllerBase
{
    private readonly IEvaluacionService _evaluacionService;

    public EvaluacionesController(IEvaluacionService evaluacionService)
    {
        _evaluacionService = evaluacionService;
    }

    /// <summary>
    /// Obtiene las evaluaciones. Con ?idResennia=1 devuelve solo las de esa reseña.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<EvaluacionRespuestaDto>>> Consultar(
        [FromQuery] int? idResennia,
        CancellationToken cancellationToken)
    {
        var lista = await _evaluacionService.ConsultarAsync(
            idResennia,
            cancellationToken);

        return Ok(lista);
    }

    /// <summary>
    /// Obtiene una evaluación por su identificador.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpGet("{idEvaluacion:int}")]
    public async Task<ActionResult<EvaluacionRespuestaDto>> ConsultarPorId(
        int idEvaluacion,
        CancellationToken cancellationToken)
    {
        var evaluacion = await _evaluacionService.ConsultarPorIdAsync(
            idEvaluacion,
            cancellationToken);

        return Ok(evaluacion);
    }

    /// <summary>
    /// Crea una evaluación.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Crear(
        EvaluacionCrearDto evaluacion,
        CancellationToken cancellationToken)
    {
        var idEvaluacion = await _evaluacionService.CrearAsync(
            evaluacion,
            cancellationToken);

        return CreatedAtAction(
            nameof(ConsultarPorId),
            new { idEvaluacion },
            new { idEvaluacion });
    }

    /// <summary>
    /// Actualiza una evaluación existente.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpPut("{idEvaluacion:int}")]
    public async Task<IActionResult> Actualizar(
        int idEvaluacion,
        EvaluacionActualizarDto evaluacion,
        CancellationToken cancellationToken)
    {
        await _evaluacionService.ActualizarAsync(
            idEvaluacion,
            evaluacion,
            cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Elimina una evaluación por su identificador.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpDelete("{idEvaluacion:int}")]
    public async Task<IActionResult> Eliminar(
        int idEvaluacion,
        CancellationToken cancellationToken)
    {
        await _evaluacionService.EliminarAsync(idEvaluacion, cancellationToken);
        return NoContent();
    }
}