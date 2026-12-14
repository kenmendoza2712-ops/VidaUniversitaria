using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vidauniversitaria.Api.DTOs.Auth;
using Vidauniversitaria.Api.DTOs.Evaluaciones;
using Vidauniversitaria.Api.DTOs.Resennias;
using Vidauniversitaria.Api.Security;
using Vidauniversitaria.Api.Services.Auth;
using Vidauniversitaria.Api.Services.Evaluaciones;
using Vidauniversitaria.Api.Services.Resennias;

namespace Vidauniversitaria.Api.Controllers.Evaluaciones;

/// <summary>Gestiona calificaciones y comentarios sin exponer evaluaciones de reseñas ocultas.</summary>
[ApiController]
[Route("api/evaluaciones")]
public sealed class EvaluacionesController : ControllerBase
{
    private readonly IEvaluacionService _evaluacionService;
    private readonly IResenniaService _resenniaService;
    private readonly IAuthService _authService;

    public EvaluacionesController(
        IEvaluacionService evaluacionService,
        IResenniaService resenniaService,
        IAuthService authService)
    {
        _evaluacionService = evaluacionService;
        _resenniaService = resenniaService;
        _authService = authService;
    }

    [AllowAnonymous]
    [HttpGet("publicas")]
    public async Task<ActionResult<List<EvaluacionRespuestaDto>>> ConsultarPublicas(
        [FromQuery] int? idResennia, CancellationToken cancellationToken) =>
        Ok(await _evaluacionService.ConsultarPublicasAsync(idResennia, cancellationToken));

    [Authorize(Roles = NombresRol.Estudiante)]
    [HttpGet("mias")]
    public async Task<ActionResult<List<EvaluacionRespuestaDto>>> ConsultarMias(CancellationToken cancellationToken)
    {
        var idEstudiante = await ObtenerIdEstudianteAsync(cancellationToken);
        if (idEstudiante is null) return Forbid();

        var resenniasPropias = (await _resenniaService.ConsultarAsync(cancellationToken))
            .Where(r => r.IdEstudiante == idEstudiante.Value).ToList();
        var evaluaciones = new List<EvaluacionRespuestaDto>();
        foreach (ResenniaRespuestaDto resennia in resenniasPropias)
            evaluaciones.AddRange(await _evaluacionService.ConsultarAsync(resennia.IdResennia, cancellationToken));

        return Ok(evaluaciones);
    }

    [Authorize(Roles = NombresRol.Administrador)]
    [HttpGet]
    public async Task<ActionResult<List<EvaluacionRespuestaDto>>> Consultar(
        [FromQuery] int? idResennia, CancellationToken cancellationToken) =>
        Ok(await _evaluacionService.ConsultarAsync(idResennia, cancellationToken));

    [Authorize(Roles = NombresRol.Administrador)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("{idEvaluacion:int}")]
    public async Task<ActionResult<EvaluacionRespuestaDto>> ConsultarPorId(
        int idEvaluacion, CancellationToken cancellationToken) =>
        Ok(await _evaluacionService.ConsultarPorIdAsync(idEvaluacion, cancellationToken));

    [Authorize(Roles = $"{NombresRol.Administrador},{NombresRol.Estudiante}")]
    [HttpPost]
    public async Task<IActionResult> Crear(EvaluacionCrearDto evaluacion, CancellationToken cancellationToken)
    {
        if (User.IsInRole(NombresRol.Estudiante))
        {
            var idEstudiante = await ObtenerIdEstudianteAsync(cancellationToken);
            if (idEstudiante is null) return Forbid();
            var resennia = await BuscarResenniaPropiaPendienteAsync(evaluacion.IdResennia, idEstudiante.Value, cancellationToken);
            if (resennia is null) return NotFound();
        }

        var idEvaluacion = await _evaluacionService.CrearAsync(evaluacion, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, new { idEvaluacion });
    }

    [Authorize(Roles = NombresRol.Administrador)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpPut("{idEvaluacion:int}")]
    public async Task<IActionResult> Actualizar(
        int idEvaluacion, EvaluacionActualizarDto evaluacion, CancellationToken cancellationToken)
    {
        await _evaluacionService.ActualizarAsync(idEvaluacion, evaluacion, cancellationToken);
        return NoContent();
    }

    [Authorize(Roles = NombresRol.Estudiante)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpPut("mias/{idEvaluacion:int}")]
    public async Task<IActionResult> ActualizarMia(
        int idEvaluacion, EvaluacionMiaActualizarDto datos, CancellationToken cancellationToken)
    {
        var idEstudiante = await ObtenerIdEstudianteAsync(cancellationToken);
        if (idEstudiante is null) return Forbid();

        var existente = await _evaluacionService.ConsultarPorIdAsync(idEvaluacion, cancellationToken);
        var resennia = await BuscarResenniaPropiaPendienteAsync(existente.IdResennia, idEstudiante.Value, cancellationToken);
        if (resennia is null) return NotFound();

        var evaluacion = new EvaluacionActualizarDto
        {
            IdResennia = existente.IdResennia,
            Calificacion = datos.Calificacion,
            Comentario = datos.Comentario
        };
        await _evaluacionService.ActualizarAsync(idEvaluacion, evaluacion, cancellationToken);
        return NoContent();
    }

    [Authorize(Roles = NombresRol.Administrador)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete("{idEvaluacion:int}")]
    public async Task<IActionResult> Eliminar(int idEvaluacion, CancellationToken cancellationToken)
    {
        await _evaluacionService.EliminarAsync(idEvaluacion, cancellationToken);
        return NoContent();
    }

    [Authorize(Roles = NombresRol.Estudiante)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete("mias/{idEvaluacion:int}")]
    public async Task<IActionResult> EliminarMia(int idEvaluacion, CancellationToken cancellationToken)
    {
        var idEstudiante = await ObtenerIdEstudianteAsync(cancellationToken);
        if (idEstudiante is null) return Forbid();

        var existente = await _evaluacionService.ConsultarPorIdAsync(idEvaluacion, cancellationToken);
        var resennia = await BuscarResenniaPropiaPendienteAsync(existente.IdResennia, idEstudiante.Value, cancellationToken);
        if (resennia is null) return NotFound();

        await _evaluacionService.EliminarAsync(idEvaluacion, cancellationToken);
        return NoContent();
    }

    private async Task<ResenniaRespuestaDto?> BuscarResenniaPropiaPendienteAsync(
        int idResennia, int idEstudiante, CancellationToken cancellationToken)
    {
        var resennia = await _resenniaService.ConsultarPorIdAsync(idResennia, cancellationToken);
        if (resennia.IdEstudiante != idEstudiante || resennia.Estado != "EnRevision") return null;
        return resennia;
    }

    private async Task<int?> ObtenerIdEstudianteAsync(CancellationToken cancellationToken)
    {
        if (!int.TryParse(User.FindFirstValue("sub"), out var idUsuario)) return null;
        PerfilRespuestaDto perfil = await _authService.ObtenerPerfilAsync(idUsuario, cancellationToken);
        return perfil.IdEstudiante;
    }
}
