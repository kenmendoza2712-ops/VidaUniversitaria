using Microsoft.AspNetCore.Mvc;
using Vidauniversitaria.Api.DTOs.Usuarios;
using Vidauniversitaria.Api.Services.Usuarios;

namespace Vidauniversitaria.Api.Controllers.Usuarios;

/// <summary>
/// Expone las operaciones HTTP para gestionar usuarios.
/// Las respuestas nunca incluyen contraseñas.
/// </summary>
[ApiController]
[Route("api/usuarios")]
public sealed class UsuariosController : ControllerBase
{
    private readonly IUsuarioService _service;

    public UsuariosController(IUsuarioService service)
    {
        _service = service;
    }

    /// <summary>
    /// Obtiene los datos públicos de todos los usuarios.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<UsuarioRespuestaDto>>> Consultar(
        CancellationToken cancellationToken)
    {
        return Ok(await _service.ConsultarAsync(cancellationToken));
    }

    /// <summary>
    /// Obtiene los datos públicos de un usuario por su identificador.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpGet("{idUsuario:int}")]
    public async Task<ActionResult<UsuarioRespuestaDto>> ConsultarPorId(
        int idUsuario,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.ConsultarPorIdAsync(idUsuario, cancellationToken));
    }

    /// <summary>
    /// Crea un usuario.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Crear(
        UsuarioCrearDto usuario,
        CancellationToken cancellationToken)
    {
        var idUsuario = await _service.CrearAsync(usuario, cancellationToken);
        return CreatedAtAction(nameof(ConsultarPorId), new { idUsuario }, new { idUsuario });
    }

    /// <summary>
    /// Actualiza un usuario. Enviar Contrasena como null conserva la contraseña actual.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpPut("{idUsuario:int}")]
    public async Task<IActionResult> Actualizar(
        int idUsuario,
        UsuarioActualizarDto usuario,
        CancellationToken cancellationToken)
    {
        await _service.ActualizarAsync(idUsuario, usuario, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Elimina un usuario.
    /// </summary>
    [ProducesResponseType(404)]
    [HttpDelete("{idUsuario:int}")]
    public async Task<IActionResult> Eliminar(
        int idUsuario,
        CancellationToken cancellationToken)
    {
        await _service.EliminarAsync(idUsuario, cancellationToken);
        return NoContent();
    }
}
