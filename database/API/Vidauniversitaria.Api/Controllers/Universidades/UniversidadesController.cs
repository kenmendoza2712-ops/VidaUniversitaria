using Microsoft.AspNetCore.Mvc;
using Vidauniversitaria.Api.DTOs.Universidades;
using Vidauniversitaria.Api.Services.Universidades;

namespace Vidauniversitaria.Api.Controllers.Universidades;

/// <summary>
/// Expone las operaciones HTTP para gestionar universidades.
/// </summary>
[ApiController]
[Route("api/universidades")]
public sealed class UniversidadesController : ControllerBase
{
    private readonly IUniversidadService _universidadService;

    public UniversidadesController(IUniversidadService universidadService)
    {
        _universidadService = universidadService;
    }

    /// <summary>
    /// Obtiene todas las universidades.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<UniversidadRespuestaDto>>> Consultar(
        CancellationToken cancellationToken)
    {
        var universidades = await _universidadService.ConsultarAsync(
            cancellationToken);

        return Ok(universidades);
    }

    /// <summary>
    /// Obtiene una universidad por su identificador.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpGet("{idUniversidad:int}")]
    public async Task<ActionResult<UniversidadRespuestaDto>> ConsultarPorId(
        int idUniversidad,
        CancellationToken cancellationToken)
    {
        var universidad = await _universidadService.ConsultarPorIdAsync(
            idUniversidad,
            cancellationToken);

        return Ok(universidad);
    }

    /// <summary>
    /// Crea una universidad.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Crear(
        UniversidadCrearDto universidad,
        CancellationToken cancellationToken)
    {
        var idUniversidad = await _universidadService.CrearAsync(
            universidad,
            cancellationToken);

        return CreatedAtAction(
            nameof(ConsultarPorId),
            new { idUniversidad },
            new { idUniversidad });
    }

    /// <summary>
    /// Actualiza una universidad existente.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpPut("{idUniversidad:int}")]
    public async Task<IActionResult> Actualizar(
        int idUniversidad,
        UniversidadActualizarDto universidad,
        CancellationToken cancellationToken)
    {
        await _universidadService.ActualizarAsync(
            idUniversidad,
            universidad,
            cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Elimina una universidad por su identificador.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpDelete("{idUniversidad:int}")]
    public async Task<IActionResult> Eliminar(
        int idUniversidad,
        CancellationToken cancellationToken)
    {
        await _universidadService.EliminarAsync(
            idUniversidad,
            cancellationToken);

        return NoContent();
    }
}