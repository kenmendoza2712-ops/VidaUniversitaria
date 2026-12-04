using Vidauniversitaria.Api.DTOs.UniversidadProfesores;

namespace Vidauniversitaria.Api.Services.UniversidadProfesores;

/// <summary>
/// Define las operaciones disponibles para gestionar la relación universidad-profesor.
/// </summary>
public interface IUniversidadProfesorService
{
    /// <summary>
    /// Obtiene las relaciones. Los dos filtros son opcionales.
    /// </summary>
    Task<List<UniversidadProfesorRespuestaDto>> ConsultarAsync(
        int? idUniversidad,
        int? idProfesor,
        CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene una relación por sus dos identificadores.
    /// </summary>
    Task<UniversidadProfesorRespuestaDto> ConsultarPorIdAsync(
        int idUniversidad,
        int idProfesor,
        CancellationToken cancellationToken);

    /// <summary>
    /// Crea la relación entre una universidad y un profesor.
    /// </summary>
    Task CrearAsync(
        UniversidadProfesorCrearDto relacion,
        CancellationToken cancellationToken);

    /// <summary>
    /// Cambia una relación existente por los nuevos valores.
    /// </summary>
    Task ActualizarAsync(
        int idUniversidad,
        int idProfesor,
        UniversidadProfesorActualizarDto relacion,
        CancellationToken cancellationToken);

    /// <summary>
    /// Elimina una relación por sus dos identificadores.
    /// </summary>
    Task EliminarAsync(
        int idUniversidad,
        int idProfesor,
        CancellationToken cancellationToken);
}