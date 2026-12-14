using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vidauniversitaria.Api.DTOs.Reportes;
using Vidauniversitaria.Api.Security;
using Vidauniversitaria.Api.Services.Reportes;

namespace Vidauniversitaria.Api.Controllers.Reportes;

[ApiController]
[Route("api/reportes")]
[Authorize(Roles = $"{NombresRol.Administrador},{NombresRol.Coordinador}")]
public sealed class ReportesController(IReporteService reportes) : ControllerBase
{
    [HttpGet("suscripciones")]
    [ProducesResponseType(typeof(List<UniversidadSuscripcionRespuestaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<UniversidadSuscripcionRespuestaDto>>> ConsultarSuscripciones(
        [FromQuery] int? idUniversidad, CancellationToken cancellationToken)
    {
        return Ok(await reportes.ConsultarSuscripcionesAsync(idUniversidad, cancellationToken));
    }

    [HttpGet("reputacion-profesores")]
    [ProducesResponseType(typeof(List<ProfesorReputacionRespuestaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ProfesorReputacionRespuestaDto>>> ConsultarReputacionProfesores(
        [FromQuery] int? idProfesor, CancellationToken cancellationToken)
    {
        return Ok(await reportes.ConsultarReputacionAsync(idProfesor, cancellationToken));
    }
}
