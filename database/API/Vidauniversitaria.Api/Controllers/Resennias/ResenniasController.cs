using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vidauniversitaria.Api.DTOs.Auth;
using Vidauniversitaria.Api.DTOs.Resennias;
using Vidauniversitaria.Api.Security;
using Vidauniversitaria.Api.Services.Auth;
using Vidauniversitaria.Api.Services.Resennias;

namespace Vidauniversitaria.Api.Controllers.Resennias;

/// <summary>Expone reseñas públicas visibles y operaciones protegidas de autoría/moderación.</summary>
[ApiController]
[Route("api/resennias")]
public sealed class ResenniasController : ControllerBase
{
    private readonly IResenniaService _resenniaService;
    private readonly IAuthService _authService;

    public ResenniasController(IResenniaService resenniaService, IAuthService authService)
    {
        _resenniaService = resenniaService;
        _authService = authService;
    }

    /// <summary>Consulta solo reseñas visibles, sin exponer el identificador del autor.</summary>
    [AllowAnonymous]
    [HttpGet("publicas")]
    public async Task<ActionResult<List<ResenniaPublicaDto>>> ConsultarPublicas(CancellationToken cancellationToken) =>
        Ok(await _resenniaService.ConsultarPublicasAsync(cancellationToken));

    [AllowAnonymous]
    [ProducesResponseType(typeof(ResenniaPublicaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("publicas/{idResennia:int}")]
    public async Task<ActionResult<ResenniaPublicaDto>> ConsultarPublicaPorId(
        int idResennia, CancellationToken cancellationToken)
    {
        var resennia = await _resenniaService.ConsultarPublicaPorIdAsync(idResennia, cancellationToken);
        return resennia is null ? NotFound() : Ok(resennia);
    }

    /// <summary>La lectura completa y la moderación se reservan a administración.</summary>
    [Authorize(Roles = NombresRol.Administrador)]
    [HttpGet]
    public async Task<ActionResult<List<ResenniaRespuestaDto>>> Consultar(CancellationToken cancellationToken) =>
        Ok(await _resenniaService.ConsultarAsync(cancellationToken));

    [Authorize(Roles = NombresRol.Administrador)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("{idResennia:int}")]
    public async Task<ActionResult<ResenniaRespuestaDto>> ConsultarPorId(
        int idResennia, CancellationToken cancellationToken) =>
        Ok(await _resenniaService.ConsultarPorIdAsync(idResennia, cancellationToken));

    [Authorize(Roles = NombresRol.Estudiante)]
    [HttpGet("mias")]
    public async Task<ActionResult<List<ResenniaRespuestaDto>>> ConsultarMias(CancellationToken cancellationToken)
    {
        var idEstudiante = await ObtenerIdEstudianteAsync(cancellationToken);
        if (idEstudiante is null) return Forbid();

        var propias = (await _resenniaService.ConsultarAsync(cancellationToken))
            .Where(r => r.IdEstudiante == idEstudiante.Value).ToList();
        return Ok(propias);
    }

    [Authorize(Roles = NombresRol.Estudiante)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("mias/{idResennia:int}")]
    public async Task<ActionResult<ResenniaRespuestaDto>> ConsultarMiaPorId(
        int idResennia, CancellationToken cancellationToken)
    {
        var idEstudiante = await ObtenerIdEstudianteAsync(cancellationToken);
        if (idEstudiante is null) return Forbid();

        var resennia = await _resenniaService.ConsultarPorIdAsync(idResennia, cancellationToken);
        return resennia.IdEstudiante == idEstudiante.Value ? Ok(resennia) : NotFound();
    }

    /// <summary>Un estudiante solo puede crear una reseña propia en estado pendiente de revisión.</summary>
    [Authorize(Roles = NombresRol.Administrador)]
    [HttpPost]
    public async Task<IActionResult> Crear(ResenniaCrearDto resennia, CancellationToken cancellationToken)
    {
        var idResennia = await _resenniaService.CrearAsync(resennia, cancellationToken);
        return CreatedAtAction(nameof(ConsultarPorId), new { idResennia }, new { idResennia });
    }

    [Authorize(Roles = NombresRol.Estudiante)]
    [HttpPost("mias")]
    public async Task<IActionResult> CrearMia(ResenniaMiaCrearDto datos, CancellationToken cancellationToken)
    {
        var idEstudiante = await ObtenerIdEstudianteAsync(cancellationToken);
        if (idEstudiante is null) return Forbid();

        var resennia = new ResenniaCrearDto
        {
            IdLeccion = datos.IdLeccion,
            IdEstudiante = idEstudiante.Value,
            Estado = "EnRevision",
            EsAnonima = datos.EsAnonima,
            FechaResennia = null
        };
        var idResennia = await _resenniaService.CrearAsync(resennia, cancellationToken);
        return CreatedAtAction(nameof(ConsultarMiaPorId), new { idResennia }, new { idResennia });
    }

    [Authorize(Roles = NombresRol.Administrador)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpPut("{idResennia:int}")]
    public async Task<IActionResult> Actualizar(
        int idResennia, ResenniaActualizarDto resennia, CancellationToken cancellationToken)
    {
        await _resenniaService.ActualizarAsync(idResennia, resennia, cancellationToken);
        return NoContent();
    }

    /// <summary>El estudiante puede corregir su reseña mientras vuelve a moderación.</summary>
    [Authorize(Roles = NombresRol.Estudiante)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpPut("mias/{idResennia:int}")]
    public async Task<IActionResult> ActualizarMia(
        int idResennia, ResenniaMiaActualizarDto datos, CancellationToken cancellationToken)
    {
        var idEstudiante = await ObtenerIdEstudianteAsync(cancellationToken);
        if (idEstudiante is null) return Forbid();

        var existente = await _resenniaService.ConsultarPorIdAsync(idResennia, cancellationToken);
        if (existente.IdEstudiante != idEstudiante.Value) return NotFound();

        // No se acepta cambiar autor, lección, fecha ni aprobar/publicar desde el cliente.
        var resennia = new ResenniaActualizarDto
        {
            IdEstudiante = idEstudiante.Value,
            IdLeccion = existente.IdLeccion,
            Estado = "EnRevision",
            EsAnonima = datos.EsAnonima,
            FechaResennia = existente.FechaResennia
        };
        await _resenniaService.ActualizarAsync(idResennia, resennia, cancellationToken);
        return NoContent();
    }

    [Authorize(Roles = NombresRol.Administrador)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete("{idResennia:int}")]
    public async Task<IActionResult> Eliminar(int idResennia, CancellationToken cancellationToken)
    {
        await _resenniaService.EliminarAsync(idResennia, cancellationToken);
        return NoContent();
    }

    [Authorize(Roles = NombresRol.Estudiante)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete("mias/{idResennia:int}")]
    public async Task<IActionResult> EliminarMia(int idResennia, CancellationToken cancellationToken)
    {
        var idEstudiante = await ObtenerIdEstudianteAsync(cancellationToken);
        if (idEstudiante is null) return Forbid();

        var resennia = await _resenniaService.ConsultarPorIdAsync(idResennia, cancellationToken);
        if (resennia.IdEstudiante != idEstudiante.Value) return NotFound();

        await _resenniaService.EliminarAsync(idResennia, cancellationToken);
        return NoContent();
    }

    private async Task<int?> ObtenerIdEstudianteAsync(CancellationToken cancellationToken)
    {
        if (!int.TryParse(User.FindFirstValue("sub"), out var idUsuario)) return null;
        PerfilRespuestaDto perfil = await _authService.ObtenerPerfilAsync(idUsuario, cancellationToken);
        return perfil.IdEstudiante;
    }
}
