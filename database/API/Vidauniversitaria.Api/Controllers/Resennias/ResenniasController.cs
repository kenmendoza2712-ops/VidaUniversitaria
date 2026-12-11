using Microsoft.AspNetCore.Mvc;
using Vidauniversitaria.Api.DTOs.Resennias;
using Vidauniversitaria.Api.Services.Resennias;

namespace Vidauniversitaria.Api.Controllers.Resennias;

/// <summary>
/// Expone las operaciones HTTP para gestionar reseñas.
/// </summary>
[ApiController]
[Route("api/resennias")]
public sealed class ResenniasController : ControllerBase
{
    private readonly IResenniaService _resenniaService;

    public ResenniasController(IResenniaService resenniaService)
    {
        _resenniaService = resenniaService;
    }

    /// <summary>
    /// Obtiene todas las reseñas.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<ResenniaRespuestaDto>>> Consultar(
        CancellationToken cancellationToken)
    {
        var lista = await _resenniaService.ConsultarAsync(cancellationToken);
        return Ok(lista);
    }

    /// <summary>
    /// Obtiene una reseña por su identificador.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpGet("{idResennia:int}")]
    public async Task<ActionResult<ResenniaRespuestaDto>> ConsultarPorId(
        int idResennia,
        CancellationToken cancellationToken)
    {
        var resennia = await _resenniaService.ConsultarPorIdAsync(
            idResennia,
            cancellationToken);

        return Ok(resennia);
    }

    /// <summary>
    /// Crea una reseña.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Crear(
        ResenniaCrearDto resennia,
        CancellationToken cancellationToken)
    {
        var idResennia = await _resenniaService.CrearAsync(
            resennia,
            cancellationToken);

        return CreatedAtAction(
            nameof(ConsultarPorId),
            new { idResennia },
            new { idResennia });
    }

    /// <summary>
    /// Actualiza una reseña existente.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpPut("{idResennia:int}")]
    public async Task<IActionResult> Actualizar(
        int idResennia,
        ResenniaActualizarDto resennia,
        CancellationToken cancellationToken)
    {
        await _resenniaService.ActualizarAsync(
            idResennia,
            resennia,
            cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Elimina una reseña (puede fallar si tiene evaluaciones relacionadas).
    /// </summary>
    [ProducesResponseType(404)]
    [HttpDelete("{idResennia:int}")]
    public async Task<IActionResult> Eliminar(
        int idResennia,
        CancellationToken cancellationToken)
    {
        await _resenniaService.EliminarAsync(idResennia, cancellationToken);
        return NoContent();
    }
}