using Microsoft.AspNetCore.Mvc;
using Vidauniversitaria.Api.DTOs.Roles;
using Vidauniversitaria.Api.Services.Roles;

namespace Vidauniversitaria.Api.Controllers.Roles;

/// <summary>
/// Expone las operaciones HTTP para gestionar roles.
/// </summary>
[ApiController]
[Route("api/roles")]
public sealed class RolesController : ControllerBase
{
    private readonly IRolService _service;

    public RolesController(IRolService service)
    {
        _service = service;
    }

    /// <summary>
    /// Obtiene todos los roles.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<RolRespuestaDto>>> Consultar(
        CancellationToken cancellationToken)
    {
        return Ok(await _service.ConsultarAsync(cancellationToken));
    }

    /// <summary>
    /// Obtiene un rol por su identificador.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpGet("{idRol:int}")]
    public async Task<ActionResult<RolRespuestaDto>> ConsultarPorId(
        int idRol,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.ConsultarPorIdAsync(idRol, cancellationToken));
    }

    /// <summary>
    /// Crea un rol.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Crear(
        RolCrearDto rol,
        CancellationToken cancellationToken)
    {
        var idRol = await _service.CrearAsync(rol, cancellationToken);
        return CreatedAtAction(nameof(ConsultarPorId), new { idRol }, new { idRol });
    }

    /// <summary>
    /// Actualiza un rol existente.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpPut("{idRol:int}")]
    public async Task<IActionResult> Actualizar(
        int idRol,
        RolActualizarDto rol,
        CancellationToken cancellationToken)
    {
        await _service.ActualizarAsync(idRol, rol, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Elimina un rol.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpDelete("{idRol:int}")]
    public async Task<IActionResult> Eliminar(
        int idRol,
        CancellationToken cancellationToken)
    {
        await _service.EliminarAsync(idRol, cancellationToken);
        return NoContent();
    }
}
