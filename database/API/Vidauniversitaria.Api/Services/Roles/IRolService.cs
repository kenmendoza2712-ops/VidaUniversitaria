using Vidauniversitaria.Api.DTOs.Roles;

namespace Vidauniversitaria.Api.Services.Roles;

/// <summary>
/// Define las operaciones de consulta y mantenimiento de roles.
/// </summary>
public interface IRolService
{
    Task<List<RolRespuestaDto>> ConsultarAsync(CancellationToken cancellationToken);
    Task<RolRespuestaDto> ConsultarPorIdAsync(int idRol, CancellationToken cancellationToken);
    Task<int> CrearAsync(RolCrearDto rol, CancellationToken cancellationToken);
    Task ActualizarAsync(int idRol, RolActualizarDto rol, CancellationToken cancellationToken);
    Task EliminarAsync(int idRol, CancellationToken cancellationToken);
}
