using Microsoft.AspNetCore.Mvc;
using Vidauniversitaria.Api.DTOs.UniversidadProfesores;
using Vidauniversitaria.Api.Services.UniversidadProfesores;

namespace Vidauniversitaria.Api.Controllers.UniversidadProfesores;

/// <summary>
/// Expone las operaciones HTTP para gestionar las relaciones
/// entre universidades y profesores.
/// </summary>
[ApiController]
[Route("api/universidad-profesores")]
public sealed class UniversidadProfesoresController : ControllerBase
{
    private readonly IUniversidadProfesorService _service;

    public UniversidadProfesoresController(IUniversidadProfesorService service)
    {
        _service = service;
    }

    /// <summary>
    /// Obtiene las relaciones. Permite filtrar por universidad o profesor.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<UniversidadProfesorRespuestaDto>>> Consultar(
        [FromQuery] int? idUniversidad,
        [FromQuery] int? idProfesor,
        CancellationToken cancellationToken)
    {
        var relaciones = await _service.ConsultarAsync(
            idUniversidad,
            idProfesor,
            cancellationToken);

        return Ok(relaciones);
    }

    /// <summary>
    /// Obtiene una relación por los identificadores de universidad y profesor.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpGet("{idUniversidad:int}/{idProfesor:int}")]
    public async Task<ActionResult<UniversidadProfesorRespuestaDto>> ConsultarPorId(
        int idUniversidad,
        int idProfesor,
        CancellationToken cancellationToken)
    {
        var relacion = await _service.ConsultarPorIdAsync(
            idUniversidad,
            idProfesor,
            cancellationToken);

        return Ok(relacion);
    }

    /// <summary>
    /// Crea una relación entre una universidad y un profesor.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Crear(
        UniversidadProfesorCrearDto relacion,
        CancellationToken cancellationToken)
    {
        await _service.CrearAsync(relacion, cancellationToken);

        return CreatedAtAction(
            nameof(ConsultarPorId),
            new
            {
                idUniversidad = relacion.IdUniversidad,
                idProfesor = relacion.IdProfesor
            },
            new
            {
                relacion.IdUniversidad,
                relacion.IdProfesor
            });
    }

    /// <summary>
    /// Actualiza una relación existente usando su pareja actual de identificadores.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpPut("{idUniversidad:int}/{idProfesor:int}")]
    public async Task<IActionResult> Actualizar(
        int idUniversidad,
        int idProfesor,
        UniversidadProfesorActualizarDto relacion,
        CancellationToken cancellationToken)
    {
        await _service.ActualizarAsync(
            idUniversidad,
            idProfesor,
            relacion,
            cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Elimina una relación por los identificadores de universidad y profesor.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpDelete("{idUniversidad:int}/{idProfesor:int}")]
    public async Task<IActionResult> Eliminar(
        int idUniversidad,
        int idProfesor,
        CancellationToken cancellationToken)
    {
        await _service.EliminarAsync(
            idUniversidad,
            idProfesor,
            cancellationToken);

        return NoContent();
    }
}