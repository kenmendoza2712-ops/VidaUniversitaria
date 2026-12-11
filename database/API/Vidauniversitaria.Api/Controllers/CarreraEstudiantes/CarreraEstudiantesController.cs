using Microsoft.AspNetCore.Mvc;
using Vidauniversitaria.Api.DTOs.CarreraEstudiantes;
using Vidauniversitaria.Api.Services.CarreraEstudiantes;

namespace Vidauniversitaria.Api.Controllers.CarreraEstudiantes;

/// <summary>
/// Expone las operaciones HTTP de la relación carrera-estudiante.
/// La llave es compuesta: idCarrera e idEstudiante.
/// </summary>
[ApiController]
[Route("api/carrera-estudiante")]
public sealed class CarreraEstudiantesController : ControllerBase
{
    private readonly ICarreraEstudianteService _carreraEstudianteService;

    public CarreraEstudiantesController(
        ICarreraEstudianteService carreraEstudianteService)
    {
        _carreraEstudianteService = carreraEstudianteService;
    }

    /// <summary>
    /// Obtiene las relaciones. Se puede filtrar con ?idCarrera=1 y/o ?idEstudiante=2.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<CarreraEstudianteRespuestaDto>>> Consultar(
        [FromQuery] int? idCarrera,
        [FromQuery] int? idEstudiante,
        CancellationToken cancellationToken)
    {
        var lista = await _carreraEstudianteService.ConsultarAsync(
            idCarrera,
            idEstudiante,
            cancellationToken);

        return Ok(lista);
    }

    /// <summary>
    /// Obtiene una relación por sus dos identificadores.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpGet("{idCarrera:int}/{idEstudiante:int}")]
    public async Task<ActionResult<CarreraEstudianteRespuestaDto>> ConsultarPorId(
        int idCarrera,
        int idEstudiante,
        CancellationToken cancellationToken)
    {
        var relacion = await _carreraEstudianteService.ConsultarPorIdAsync(
            idCarrera,
            idEstudiante,
            cancellationToken);

        return Ok(relacion);
    }

    /// <summary>
    /// Inscribe un estudiante en una carrera.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Crear(
        CarreraEstudianteCrearDto relacion,
        CancellationToken cancellationToken)
    {
        await _carreraEstudianteService.CrearAsync(relacion, cancellationToken);

        return CreatedAtAction(
            nameof(ConsultarPorId),
            new
            {
                idCarrera = relacion.IdCarrera,
                idEstudiante = relacion.IdEstudiante
            },
            relacion);
    }

    /// <summary>
    /// Cambia una relación existente por los nuevos valores del cuerpo.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpPut("{idCarrera:int}/{idEstudiante:int}")]
    public async Task<IActionResult> Actualizar(
        int idCarrera,
        int idEstudiante,
        CarreraEstudianteActualizarDto relacion,
        CancellationToken cancellationToken)
    {
        await _carreraEstudianteService.ActualizarAsync(
            idCarrera,
            idEstudiante,
            relacion,
            cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Elimina una relación por sus dos identificadores.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpDelete("{idCarrera:int}/{idEstudiante:int}")]
    public async Task<IActionResult> Eliminar(
        int idCarrera,
        int idEstudiante,
        CancellationToken cancellationToken)
    {
        await _carreraEstudianteService.EliminarAsync(
            idCarrera,
            idEstudiante,
            cancellationToken);

        return NoContent();
    }
}