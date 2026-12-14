using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vidauniversitaria.Api.DTOs.Auth;
using Vidauniversitaria.Api.Security;
using Vidauniversitaria.Api.Services.Auth;

namespace Vidauniversitaria.Api.Controllers.Auth;

/// <summary>
/// Autenticación: login con JWT, registro público y acciones de la propia cuenta.
/// El identificador del usuario sale siempre del claim "sub" del token, nunca del cuerpo,
/// la ruta o la query (excepto el usuario objetivo de las acciones de administrador).
/// </summary>
[ApiController]
[Route("api/auth")]
[Authorize]
[AuthExceptionFilter]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthService _service;

    public AuthController(IAuthService service)
    {
        _service = service;
    }

    /// <summary>
    /// Inicia sesión y devuelve el token JWT con los datos públicos del usuario.
    /// </summary>
    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginRespuestaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<LoginRespuestaDto>> Login(
        LoginDto credenciales,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.LoginAsync(credenciales, cancellationToken));
    }

    /// <summary>
    /// Registro público. La cuenta se crea siempre con el rol Estudiante.
    /// </summary>
    [AllowAnonymous]
    [HttpPost("registro")]
    [ProducesResponseType(typeof(RegistroRespuestaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Registrar(
        RegistroDto registro,
        CancellationToken cancellationToken)
    {
        var respuesta = await _service.RegistrarAsync(registro, cancellationToken);
        // El perfil requiere JWT; tras el registro el cliente aún no tiene token.
        return StatusCode(StatusCodes.Status201Created, respuesta);
    }

    /// <summary>
    /// Registra el cierre de sesión. El token sigue siendo válido hasta que expire.
    /// </summary>
    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        if (!TryObtenerIdUsuario(out var idUsuario))
        {
            return Unauthorized();
        }

        await _service.LogoutAsync(idUsuario, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Devuelve el perfil del usuario del token.
    /// </summary>
    [HttpGet("perfil")]
    [ProducesResponseType(typeof(PerfilRespuestaDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<PerfilRespuestaDto>> ObtenerPerfil(CancellationToken cancellationToken)
    {
        if (!TryObtenerIdUsuario(out var idUsuario))
        {
            return Unauthorized();
        }

        return Ok(await _service.ObtenerPerfilAsync(idUsuario, cancellationToken));
    }

    /// <summary>
    /// Devuelve los últimos eventos de autenticación del usuario del token.
    /// </summary>
    [HttpGet("historial")]
    [ProducesResponseType(typeof(List<HistorialRespuestaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<HistorialRespuestaDto>>> ConsultarHistorial(
        [FromQuery, Range(1, 100)] int top = 20,
        CancellationToken cancellationToken = default)
    {
        if (!TryObtenerIdUsuario(out var idUsuario))
        {
            return Unauthorized();
        }

        return Ok(await _service.ConsultarHistorialAsync(idUsuario, top, cancellationToken));
    }

    /// <summary>
    /// Cambia la contraseña del usuario del token.
    /// </summary>
    [HttpPut("contrasena")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> CambiarContrasena(
        CambiarContrasenaDto datos,
        CancellationToken cancellationToken)
    {
        if (!TryObtenerIdUsuario(out var idUsuario))
        {
            return Unauthorized();
        }

        await _service.CambiarContrasenaAsync(idUsuario, datos, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Cambia el rol de un usuario. Solo administradores; el administrador sale del token.
    /// </summary>
    [Authorize(Roles = NombresRol.Administrador)]
    [HttpPut("usuarios/{idUsuario:int}/rol")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CambiarRol(
        int idUsuario,
        CambiarRolDto datos,
        CancellationToken cancellationToken)
    {
        if (!TryObtenerIdUsuario(out var idAdmin))
        {
            return Unauthorized();
        }

        await _service.CambiarRolAsync(idAdmin, idUsuario, datos.IdRol, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Restablece la contraseña de otro usuario. Solo administradores; el administrador sale del token.
    /// </summary>
    [Authorize(Roles = NombresRol.Administrador)]
    [HttpPut("usuarios/{idUsuario:int}/contrasena")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RestablecerContrasena(
        int idUsuario,
        RestablecerContrasenaDto datos,
        CancellationToken cancellationToken)
    {
        if (!TryObtenerIdUsuario(out var idAdmin))
        {
            return Unauthorized();
        }

        await _service.RestablecerContrasenaAsync(idAdmin, idUsuario, datos.ContrasenaNueva, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Lee el identificador del usuario desde el claim "sub" del token validado.
    /// </summary>
    private bool TryObtenerIdUsuario(out int idUsuario)
    {
        return int.TryParse(User.FindFirst("sub")?.Value, out idUsuario);
    }
}
