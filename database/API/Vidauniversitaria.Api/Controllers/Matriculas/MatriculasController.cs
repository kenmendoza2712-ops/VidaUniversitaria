using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vidauniversitaria.Api.DTOs.Auth;
using Vidauniversitaria.Api.DTOs.Matriculas;
using Vidauniversitaria.Api.Security;
using Vidauniversitaria.Api.Services.Auth;
using Vidauniversitaria.Api.Services.Matriculas;

namespace Vidauniversitaria.Api.Controllers.Matriculas;

/// <summary>Expone matrículas con acceso de estudiante limitado a sus propios registros.</summary>
[ApiController]
[Route("api/matriculas")]
public sealed class MatriculasController : ControllerBase
{
    private readonly IMatriculaService _matriculaService;
    private readonly IAuthService _authService;

    public MatriculasController(IMatriculaService matriculaService, IAuthService authService)
    {
        _matriculaService = matriculaService;
        _authService = authService;
    }

    [Authorize(Roles = $"{NombresRol.Administrador},{NombresRol.Estudiante}")]
    [HttpGet]
    public async Task<ActionResult<List<MatriculaRespuestaDto>>> Consultar(CancellationToken cancellationToken)
    {
        var lista = await _matriculaService.ConsultarAsync(cancellationToken);
        if (!User.IsInRole(NombresRol.Estudiante)) return Ok(lista);

        var idEstudiante = await ObtenerIdEstudianteAsync(cancellationToken);
        return idEstudiante is null
            ? Forbid()
            : Ok(lista.Where(m => m.IdEstudiante == idEstudiante.Value).ToList());
    }

    [Authorize(Roles = $"{NombresRol.Administrador},{NombresRol.Estudiante}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("{idMatricula:int}")]
    public async Task<ActionResult<MatriculaRespuestaDto>> ConsultarPorId(
        int idMatricula, CancellationToken cancellationToken)
    {
        var matricula = await _matriculaService.ConsultarPorIdAsync(idMatricula, cancellationToken);
        if (User.IsInRole(NombresRol.Estudiante))
        {
            var idEstudiante = await ObtenerIdEstudianteAsync(cancellationToken);
            if (idEstudiante is null) return Forbid();
            if (matricula.IdEstudiante != idEstudiante.Value) return NotFound();
        }
        return Ok(matricula);
    }

    [Authorize(Roles = NombresRol.Administrador)]
    [HttpPost]
    public async Task<IActionResult> Crear(MatriculaCrearDto matricula, CancellationToken cancellationToken)
    {
        var idMatricula = await _matriculaService.CrearAsync(matricula, cancellationToken);
        return CreatedAtAction(nameof(ConsultarPorId), new { idMatricula }, new { idMatricula });
    }

    /// <summary>Inscripción propia: el estudiante no envía su id ni puede escoger estado/fecha.</summary>
    [Authorize(Roles = NombresRol.Estudiante)]
    [HttpPost("mia")]
    public async Task<IActionResult> CrearMia(CancellationToken cancellationToken)
    {
        var idEstudiante = await ObtenerIdEstudianteAsync(cancellationToken);
        if (idEstudiante is null) return Forbid();

        var idMatricula = await _matriculaService.CrearAsync(
            new MatriculaCrearDto { IdEstudiante = idEstudiante.Value, Estado = "Matriculado" },
            cancellationToken);
        return CreatedAtAction(nameof(ConsultarPorId), new { idMatricula }, new { idMatricula });
    }

    [Authorize(Roles = NombresRol.Administrador)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpPut("{idMatricula:int}")]
    public async Task<IActionResult> Actualizar(
        int idMatricula, MatriculaActualizarDto matricula, CancellationToken cancellationToken)
    {
        await _matriculaService.ActualizarAsync(idMatricula, matricula, cancellationToken);
        return NoContent();
    }

    [Authorize(Roles = NombresRol.Estudiante)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpPut("mias/{idMatricula:int}")]
    public async Task<IActionResult> ActualizarMia(
        int idMatricula, MatriculaMiaActualizarDto datos, CancellationToken cancellationToken)
    {
        var idEstudiante = await ObtenerIdEstudianteAsync(cancellationToken);
        if (idEstudiante is null) return Forbid();

        var existente = await _matriculaService.ConsultarPorIdAsync(idMatricula, cancellationToken);
        if (existente.IdEstudiante != idEstudiante.Value) return NotFound();

        await _matriculaService.ActualizarAsync(idMatricula, new MatriculaActualizarDto
        {
            IdEstudiante = idEstudiante.Value,
            FechaMatricula = existente.FechaMatricula,
            Estado = datos.Estado
        }, cancellationToken);
        return NoContent();
    }

    [Authorize(Roles = NombresRol.Administrador)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete("{idMatricula:int}")]
    public async Task<IActionResult> Eliminar(int idMatricula, CancellationToken cancellationToken)
    {
        await _matriculaService.EliminarAsync(idMatricula, cancellationToken);
        return NoContent();
    }

    [Authorize(Roles = NombresRol.Estudiante)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete("mias/{idMatricula:int}")]
    public async Task<IActionResult> EliminarMia(int idMatricula, CancellationToken cancellationToken)
    {
        var idEstudiante = await ObtenerIdEstudianteAsync(cancellationToken);
        if (idEstudiante is null) return Forbid();

        var existente = await _matriculaService.ConsultarPorIdAsync(idMatricula, cancellationToken);
        if (existente.IdEstudiante != idEstudiante.Value) return NotFound();

        await _matriculaService.EliminarAsync(idMatricula, cancellationToken);
        return NoContent();
    }

    private async Task<int?> ObtenerIdEstudianteAsync(CancellationToken cancellationToken)
    {
        if (!int.TryParse(User.FindFirstValue("sub"), out var idUsuario)) return null;
        PerfilRespuestaDto perfil = await _authService.ObtenerPerfilAsync(idUsuario, cancellationToken);
        return perfil.IdEstudiante;
    }
}
