using Microsoft.AspNetCore.Mvc;
using Vidauniversitaria.Api.DTOs.Profesores;
using Vidauniversitaria.Api.Services.Profesores;

namespace Vidauniversitaria.Api.Controllers.Profesores;

/// <summary>
/// Expone las operaciones HTTP para gestionar profesores.
/// </summary>
[ApiController]
[Route("api/profesores")]
public sealed class ProfesoresController : ControllerBase
{
    private readonly IProfesorService _profesorService;

    public ProfesoresController(IProfesorService profesorService)
    {
        _profesorService = profesorService;
    }

    /// <summary>
    /// Obtiene todos los profesores.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<ProfesorRespuestaDto>>> Consultar(
        CancellationToken cancellationToken)
    {
        var profesores = await _profesorService.ConsultarAsync(
            cancellationToken);

        return Ok(profesores);
    }

    /// <summary>
    /// Obtiene un profesor por su identificador.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpGet("{idProfesor:int}")]
    public async Task<ActionResult<ProfesorRespuestaDto>> ConsultarPorId(
        int idProfesor,
        CancellationToken cancellationToken)
    {
        var profesor = await _profesorService.ConsultarPorIdAsync(
            idProfesor,
            cancellationToken);

        return Ok(profesor);
    }

    /// <summary>
    /// Crea un profesor.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Crear(
        ProfesorCrearDto profesor,
        CancellationToken cancellationToken)
    {
        var idProfesor = await _profesorService.CrearAsync(
            profesor,
            cancellationToken);

        return CreatedAtAction(
            nameof(ConsultarPorId),
            new { idProfesor },
            new { idProfesor });
    }

    /// <summary>
    /// Actualiza un profesor existente.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpPut("{idProfesor:int}")]
    public async Task<IActionResult> Actualizar(
        int idProfesor,
        ProfesorActualizarDto profesor,
        CancellationToken cancellationToken)
    {
        await _profesorService.ActualizarAsync(
            idProfesor,
            profesor,
            cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Elimina un profesor por su identificador.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpDelete("{idProfesor:int}")]
    public async Task<IActionResult> Eliminar(
        int idProfesor,
        CancellationToken cancellationToken)
    {
        await _profesorService.EliminarAsync(
            idProfesor,
            cancellationToken);

        return NoContent();
    }
}