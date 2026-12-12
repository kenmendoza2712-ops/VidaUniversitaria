using Microsoft.AspNetCore.Mvc;
using Vidauniversitaria.Api.DTOs.Estudiantes;
using Vidauniversitaria.Api.Services.Estudiantes;

namespace Vidauniversitaria.Api.Controllers.Estudiantes;

/// <summary>
/// Expone las operaciones HTTP para gestionar estudiantes.
/// </summary>
[ApiController]
[Route("api/estudiantes")]
public sealed class EstudiantesController : ControllerBase
{
    private readonly IEstudianteService _estudianteService;

    public EstudiantesController(IEstudianteService estudianteService)
    {
        _estudianteService = estudianteService;
    }

    /// <summary>
    /// Obtiene todos los estudiantes.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<EstudianteRespuestaDto>>> Consultar(
        CancellationToken cancellationToken)
    {
        var lista = await _estudianteService.ConsultarAsync(cancellationToken);
        return Ok(lista);
    }

    /// <summary>
    /// Obtiene un estudiante por su identificador.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpGet("{idEstudiante:int}")]
    public async Task<ActionResult<EstudianteRespuestaDto>> ConsultarPorId(
        int idEstudiante,
        CancellationToken cancellationToken)
    {
        var estudiante = await _estudianteService.ConsultarPorIdAsync(
            idEstudiante,
            cancellationToken);

        return Ok(estudiante);
    }

    /// <summary>
    /// Crea un estudiante.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Crear(
        EstudianteCrearDto estudiante,
        CancellationToken cancellationToken)
    {
        var idEstudiante = await _estudianteService.CrearAsync(
            estudiante,
            cancellationToken);

        return CreatedAtAction(
            nameof(ConsultarPorId),
            new { idEstudiante },
            new { idEstudiante });
    }

    /// <summary>
    /// Actualiza un estudiante existente.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpPut("{idEstudiante:int}")]
    public async Task<IActionResult> Actualizar(
        int idEstudiante,
        EstudianteActualizarDto estudiante,
        CancellationToken cancellationToken)
    {
        await _estudianteService.ActualizarAsync(
            idEstudiante,
            estudiante,
            cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Elimina un estudiante (puede fallar si tiene matrículas o reseñas relacionadas).
    /// </summary>
    [ProducesResponseType(404)]
    [HttpDelete("{idEstudiante:int}")]
    public async Task<IActionResult> Eliminar(
        int idEstudiante,
        CancellationToken cancellationToken)
    {
        await _estudianteService.EliminarAsync(idEstudiante, cancellationToken);
        return NoContent();
    }
}