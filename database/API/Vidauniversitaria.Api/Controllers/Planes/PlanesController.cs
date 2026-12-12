using Microsoft.AspNetCore.Mvc;
using Vidauniversitaria.Api.DTOs.Planes;
using Vidauniversitaria.Api.Services.Planes;

namespace Vidauniversitaria.Api.Controllers.Planes;

/// <summary>
/// Expone las operaciones HTTP para gestionar planes.
/// </summary>
[ApiController]
[Route("api/planes")]
public sealed class PlanesController : ControllerBase
{
    private readonly IPlanService _planService;

    public PlanesController(IPlanService planService)
    {
        _planService = planService;
    }

    /// <summary>
    /// Obtiene todos los planes.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<PlanRespuestaDto>>> Consultar(
        CancellationToken cancellationToken)
    {
        var planes = await _planService.ConsultarAsync(cancellationToken);
        return Ok(planes);
    }

    /// <summary>
    /// Obtiene un plan por su identificador.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpGet("{idPlan:int}")]
    public async Task<ActionResult<PlanRespuestaDto>> ConsultarPorId(
        int idPlan,
        CancellationToken cancellationToken)
    {
        var plan = await _planService.ConsultarPorIdAsync(
            idPlan,
            cancellationToken);

        return Ok(plan);
    }

    /// <summary>
    /// Crea un plan.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Crear(
        PlanCrearDto plan,
        CancellationToken cancellationToken)
    {
        var idPlan = await _planService.CrearAsync(plan, cancellationToken);

        return CreatedAtAction(
            nameof(ConsultarPorId),
            new { idPlan },
            new { idPlan });
    }

    /// <summary>
    /// Actualiza un plan existente.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpPut("{idPlan:int}")]
    public async Task<IActionResult> Actualizar(
        int idPlan,
        PlanActualizarDto plan,
        CancellationToken cancellationToken)
    {
        await _planService.ActualizarAsync(
            idPlan,
            plan,
            cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Elimina un plan por su identificador.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpDelete("{idPlan:int}")]
    public async Task<IActionResult> Eliminar(
        int idPlan,
        CancellationToken cancellationToken)
    {
        await _planService.EliminarAsync(idPlan, cancellationToken);
        return NoContent();
    }
}