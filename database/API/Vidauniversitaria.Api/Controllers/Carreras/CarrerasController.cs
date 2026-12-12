using Microsoft.AspNetCore.Mvc;
using Vidauniversitaria.Api.DTOs.Carreras;
using Vidauniversitaria.Api.Services.Carreras;

namespace Vidauniversitaria.Api.Controllers.Carreras;

/// <summary>
/// Expone las operaciones HTTP para gestionar carreras.
/// </summary>
[ApiController]
[Route("api/carreras")]
public sealed class CarrerasController : ControllerBase
{
    private readonly ICarreraService _carreraService;

    public CarrerasController(ICarreraService carreraService)
    {
        _carreraService = carreraService;
    }

    /// <summary>
    /// Obtiene todas las carreras.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<CarreraRespuestaDto>>> Consultar(
        CancellationToken cancellationToken)
    {
        var carreras = await _carreraService.ConsultarAsync(cancellationToken);
        return Ok(carreras);
    }

    /// <summary>
    /// Obtiene una carrera por su identificador.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpGet("{idCarrera:int}")]
    public async Task<ActionResult<CarreraRespuestaDto>> ConsultarPorId(
        int idCarrera,
        CancellationToken cancellationToken)
    {
        var carrera = await _carreraService.ConsultarPorIdAsync(
            idCarrera,
            cancellationToken);

        return Ok(carrera);
    }

    /// <summary>
    /// Crea una carrera.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Crear(
        CarreraCrearDto carrera,
        CancellationToken cancellationToken)
    {
        var idCarrera = await _carreraService.CrearAsync(
            carrera,
            cancellationToken);

        return CreatedAtAction(
            nameof(ConsultarPorId),
            new { idCarrera },
            new { idCarrera });
    }

    /// <summary>
    /// Actualiza una carrera existente.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpPut("{idCarrera:int}")]
    public async Task<IActionResult> Actualizar(
        int idCarrera,
        CarreraActualizarDto carrera,
        CancellationToken cancellationToken)
    {
        await _carreraService.ActualizarAsync(
            idCarrera,
            carrera,
            cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Elimina una carrera por su identificador.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpDelete("{idCarrera:int}")]
    public async Task<IActionResult> Eliminar(
        int idCarrera,
        CancellationToken cancellationToken)
    {
        await _carreraService.EliminarAsync(idCarrera, cancellationToken);
        return NoContent();
    }
}