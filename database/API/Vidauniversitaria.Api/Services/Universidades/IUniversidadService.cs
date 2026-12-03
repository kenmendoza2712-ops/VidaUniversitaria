using Vidauniversitaria.Api.DTOs.Universidades;

namespace Vidauniversitaria.Api.Services.Universidades;

/// <summary>
/// Define las operaciones disponibles para gestionar universidades.
/// </summary>
public interface IUniversidadService
{
    /// <summary>
    /// Obtiene todas las universidades.
    /// </summary>
    Task<List<UniversidadRespuestaDto>> ConsultarAsync(
        CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene una universidad por su identificador.
    /// </summary>
    Task<UniversidadRespuestaDto> ConsultarPorIdAsync(
        int idUniversidad,
        CancellationToken cancellationToken);

    /// <summary>
    /// Crea una universidad y devuelve el identificador generado.
    /// </summary>
    Task<int> CrearAsync(
        UniversidadCrearDto universidad,
        CancellationToken cancellationToken);

    /// <summary>
    /// Actualiza una universidad existente.
    /// </summary>
    Task ActualizarAsync(
        int idUniversidad,
        UniversidadActualizarDto universidad,
        CancellationToken cancellationToken);

    /// <summary>
    /// Elimina una universidad por su identificador.
    /// </summary>
    Task EliminarAsync(
        int idUniversidad,
        CancellationToken cancellationToken);
}