using Vidauniversitaria.Api.DTOs.Auth;

namespace Vidauniversitaria.Api.Services.Auth;

/// <summary>
/// Operaciones de autenticación. Todas usan los procedimientos VidaU.sp_Auth_*.
/// </summary>
public interface IAuthService
{
    Task<LoginRespuestaDto> LoginAsync(LoginDto credenciales, CancellationToken cancellationToken);
    Task<RegistroRespuestaDto> RegistrarAsync(RegistroDto registro, CancellationToken cancellationToken);
    Task LogoutAsync(int idUsuario, CancellationToken cancellationToken);
    Task<PerfilRespuestaDto> ObtenerPerfilAsync(int idUsuario, CancellationToken cancellationToken);
    Task<List<HistorialRespuestaDto>> ConsultarHistorialAsync(int idUsuario, int top, CancellationToken cancellationToken);
    Task CambiarContrasenaAsync(int idUsuario, CambiarContrasenaDto datos, CancellationToken cancellationToken);
    Task CambiarRolAsync(int idUsuarioAdmin, int idUsuarioObjetivo, int idRolNuevo, CancellationToken cancellationToken);
    Task RestablecerContrasenaAsync(int idUsuarioAdmin, int idUsuarioObjetivo, string contrasenaNueva, CancellationToken cancellationToken);
}
