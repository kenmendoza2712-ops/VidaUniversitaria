using Microsoft.AspNetCore.Mvc;
using Vidauniversitaria.Api.DTOs.CarreraCursos;
using Vidauniversitaria.Api.Services.CarreraCursos;

namespace Vidauniversitaria.Api.Controllers.CarreraCursos;

/// <summary>
/// Expone las operaciones HTTP de la relación carrera-curso.
/// La llave es compuesta: idCarrera e idCurso.
/// </summary>
[ApiController]
[Route("api/carrera-curso")]
public sealed class CarreraCursosController : ControllerBase
{
    private readonly ICarreraCursoService _carreraCursoService;

    public CarreraCursosController(ICarreraCursoService carreraCursoService)
    {
        _carreraCursoService = carreraCursoService;
    }

    /// <summary>
    /// Obtiene las relaciones. Se puede filtrar con ?idCarrera=1 y/o ?idCurso=2.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<CarreraCursoRespuestaDto>>> Consultar(
        [FromQuery] int? idCarrera,
        [FromQuery] int? idCurso,
        CancellationToken cancellationToken)
    {
        var lista = await _carreraCursoService.ConsultarAsync(
            idCarrera,
            idCurso,
            cancellationToken);

        return Ok(lista);
    }

    /// <summary>
    /// Obtiene una relación por sus dos identificadores.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpGet("{idCarrera:int}/{idCurso:int}")]
    public async Task<ActionResult<CarreraCursoRespuestaDto>> ConsultarPorId(
        int idCarrera,
        int idCurso,
        CancellationToken cancellationToken)
    {
        var relacion = await _carreraCursoService.ConsultarPorIdAsync(
            idCarrera,
            idCurso,
            cancellationToken);

        return Ok(relacion);
    }

    /// <summary>
    /// Asocia un curso con una carrera.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Crear(
        CarreraCursoCrearDto relacion,
        CancellationToken cancellationToken)
    {
        await _carreraCursoService.CrearAsync(relacion, cancellationToken);

        return CreatedAtAction(
            nameof(ConsultarPorId),
            new
            {
                idCarrera = relacion.IdCarrera,
                idCurso = relacion.IdCurso
            },
            relacion);
    }

    /// <summary>
    /// Cambia una relación existente por los nuevos valores del cuerpo.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpPut("{idCarrera:int}/{idCurso:int}")]
    public async Task<IActionResult> Actualizar(
        int idCarrera,
        int idCurso,
        CarreraCursoActualizarDto relacion,
        CancellationToken cancellationToken)
    {
        await _carreraCursoService.ActualizarAsync(
            idCarrera,
            idCurso,
            relacion,
            cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Elimina una relación por sus dos identificadores.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpDelete("{idCarrera:int}/{idCurso:int}")]
    public async Task<IActionResult> Eliminar(
        int idCarrera,
        int idCurso,
        CancellationToken cancellationToken)
    {
        await _carreraCursoService.EliminarAsync(
            idCarrera,
            idCurso,
            cancellationToken);

        return NoContent();
    }
}