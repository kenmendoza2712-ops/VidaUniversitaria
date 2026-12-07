using Vidauniversitaria.Api.DTOs.Usuarios;

namespace Vidauniversitaria.Api.Services.Usuarios;

/// <summary>
/// Define las operaciones de consulta y mantenimiento de usuarios.
/// </summary>
public interface IUsuarioService
{
    Task<List<UsuarioRespuestaDto>> ConsultarAsync(CancellationToken cancellationToken);
    Task<UsuarioRespuestaDto> ConsultarPorIdAsync(int idUsuario, CancellationToken cancellationToken);
    Task<int> CrearAsync(UsuarioCrearDto usuario, CancellationToken cancellationToken);
    Task ActualizarAsync(int idUsuario, UsuarioActualizarDto usuario, CancellationToken cancellationToken);
    Task EliminarAsync(int idUsuario, CancellationToken cancellationToken);
}
