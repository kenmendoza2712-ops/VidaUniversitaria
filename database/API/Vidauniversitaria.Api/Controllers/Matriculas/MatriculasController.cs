using Microsoft.AspNetCore.Mvc;
using Vidauniversitaria.Api.DTOs.Matriculas;
using Vidauniversitaria.Api.Services.Matriculas;

namespace Vidauniversitaria.Api.Controllers.Matriculas;

/// <summary>
/// Expone las operaciones HTTP para gestionar matrículas.
/// </summary>
[ApiController]
[Route("api/matriculas")]
public sealed class MatriculasController : ControllerBase
{
    private readonly IMatriculaService _matriculaService;

    public MatriculasController(IMatriculaService matriculaService)
    {
        _matriculaService = matriculaService;
    }

    /// <summary>
    /// Obtiene todas las matrículas.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<MatriculaRespuestaDto>>> Consultar(
        CancellationToken cancellationToken)
    {
        var lista = await _matriculaService.ConsultarAsync(cancellationToken);
        return Ok(lista);
    }

    /// <summary>
    /// Obtiene una matrícula por su identificador.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpGet("{idMatricula:int}")]
    public async Task<ActionResult<MatriculaRespuestaDto>> ConsultarPorId(
        int idMatricula,
        CancellationToken cancellationToken)
    {
        var matricula = await _matriculaService.ConsultarPorIdAsync(
            idMatricula,
            cancellationToken);

        return Ok(matricula);
    }

    /// <summary>
    /// Crea una matrícula.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Crear(
        MatriculaCrearDto matricula,
        CancellationToken cancellationToken)
    {
        var idMatricula = await _matriculaService.CrearAsync(
            matricula,
            cancellationToken);

        return CreatedAtAction(
            nameof(ConsultarPorId),
            new { idMatricula },
            new { idMatricula });
    }

    /// <summary>
    /// Actualiza una matrícula existente.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpPut("{idMatricula:int}")]
    public async Task<IActionResult> Actualizar(
        int idMatricula,
        MatriculaActualizarDto matricula,
        CancellationToken cancellationToken)
    {
        await _matriculaService.ActualizarAsync(
            idMatricula,
            matricula,
            cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Elimina una matrícula por su identificador.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpDelete("{idMatricula:int}")]
    public async Task<IActionResult> Eliminar(
        int idMatricula,
        CancellationToken cancellationToken)
    {
        await _matriculaService.EliminarAsync(idMatricula, cancellationToken);
        return NoContent();
    }
}