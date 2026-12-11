using Microsoft.AspNetCore.Mvc;
using Vidauniversitaria.Api.DTOs.SedeCarreras;
using Vidauniversitaria.Api.Services.SedeCarreras;

namespace Vidauniversitaria.Api.Controllers.SedeCarreras;

/// <summary>
/// Expone las operaciones HTTP de la relación sede-carrera.
/// La llave es compuesta: idSede e idCarrera.
/// </summary>
[ApiController]
[Route("api/sede-carrera")]
public sealed class SedeCarrerasController : ControllerBase
{
    private readonly ISedeCarreraService _sedeCarreraService;

    public SedeCarrerasController(ISedeCarreraService sedeCarreraService)
    {
        _sedeCarreraService = sedeCarreraService;
    }

    /// <summary>
    /// Obtiene las relaciones. Se puede filtrar con ?idSede=1 y/o ?idCarrera=2.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<SedeCarreraRespuestaDto>>> Consultar(
        [FromQuery] int? idSede,
        [FromQuery] int? idCarrera,
        CancellationToken cancellationToken)
    {
        var lista = await _sedeCarreraService.ConsultarAsync(
            idSede,
            idCarrera,
            cancellationToken);

        return Ok(lista);
    }

    /// <summary>
    /// Obtiene una relación por sus dos identificadores.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpGet("{idSede:int}/{idCarrera:int}")]
    public async Task<ActionResult<SedeCarreraRespuestaDto>> ConsultarPorId(
        int idSede,
        int idCarrera,
        CancellationToken cancellationToken)
    {
        var relacion = await _sedeCarreraService.ConsultarPorIdAsync(
            idSede,
            idCarrera,
            cancellationToken);

        return Ok(relacion);
    }

    /// <summary>
    /// Asocia una carrera con una sede.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Crear(
        SedeCarreraCrearDto relacion,
        CancellationToken cancellationToken)
    {
        await _sedeCarreraService.CrearAsync(relacion, cancellationToken);

        return CreatedAtAction(
            nameof(ConsultarPorId),
            new
            {
                idSede = relacion.IdSede,
                idCarrera = relacion.IdCarrera
            },
            relacion);
    }

    /// <summary>
    /// Cambia una relación existente por los nuevos valores del cuerpo.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpPut("{idSede:int}/{idCarrera:int}")]
    public async Task<IActionResult> Actualizar(
        int idSede,
        int idCarrera,
        SedeCarreraActualizarDto relacion,
        CancellationToken cancellationToken)
    {
        await _sedeCarreraService.ActualizarAsync(
            idSede,
            idCarrera,
            relacion,
            cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Elimina una relación por sus dos identificadores.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpDelete("{idSede:int}/{idCarrera:int}")]
    public async Task<IActionResult> Eliminar(
        int idSede,
        int idCarrera,
        CancellationToken cancellationToken)
    {
        await _sedeCarreraService.EliminarAsync(
            idSede,
            idCarrera,
            cancellationToken);

        return NoContent();
    }
}