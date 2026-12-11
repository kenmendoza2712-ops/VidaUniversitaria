using Microsoft.AspNetCore.Mvc;
using Vidauniversitaria.Api.DTOs.Cursos;
using Vidauniversitaria.Api.Services.Cursos;

namespace Vidauniversitaria.Api.Controllers.Cursos;

/// <summary>
/// Expone las operaciones HTTP para gestionar cursos.
/// </summary>
[ApiController]
[Route("api/cursos")]
public sealed class CursosController : ControllerBase
{
    private readonly ICursoService _cursoService;

    public CursosController(ICursoService cursoService)
    {
        _cursoService = cursoService;
    }

    /// <summary>
    /// Obtiene todos los cursos.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<CursoRespuestaDto>>> Consultar(
        CancellationToken cancellationToken)
    {
        var cursos = await _cursoService.ConsultarAsync(cancellationToken);
        return Ok(cursos);
    }

    /// <summary>
    /// Obtiene un curso por su identificador.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpGet("{idCurso:int}")]
    public async Task<ActionResult<CursoRespuestaDto>> ConsultarPorId(
        int idCurso,
        CancellationToken cancellationToken)
    {
        var curso = await _cursoService.ConsultarPorIdAsync(
            idCurso,
            cancellationToken);

        return Ok(curso);
    }

    /// <summary>
    /// Crea un curso.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Crear(
        CursoCrearDto curso,
        CancellationToken cancellationToken)
    {
        var idCurso = await _cursoService.CrearAsync(
            curso,
            cancellationToken);

        return CreatedAtAction(
            nameof(ConsultarPorId),
            new { idCurso },
            new { idCurso });
    }

    /// <summary>
    /// Actualiza un curso existente.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpPut("{idCurso:int}")]
    public async Task<IActionResult> Actualizar(
        int idCurso,
        CursoActualizarDto curso,
        CancellationToken cancellationToken)
    {
        await _cursoService.ActualizarAsync(
            idCurso,
            curso,
            cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Elimina un curso por su identificador.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpDelete("{idCurso:int}")]
    public async Task<IActionResult> Eliminar(
        int idCurso,
        CancellationToken cancellationToken)
    {
        await _cursoService.EliminarAsync(idCurso, cancellationToken);
        return NoContent();
    }
}