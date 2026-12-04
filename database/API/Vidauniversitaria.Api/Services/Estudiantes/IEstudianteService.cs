using Vidauniversitaria.Api.DTOs.Estudiantes;

namespace Vidauniversitaria.Api.Services.Estudiantes;

/// <summary>
/// Define las operaciones disponibles para gestionar estudiantes.
/// </summary>
public interface IEstudianteService
{
    /// <summary>
    /// Obtiene todos los estudiantes.
    /// </summary>
    Task<List<EstudianteRespuestaDto>> ConsultarAsync(
        CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene un estudiante por su identificador.
    /// </summary>
    Task<EstudianteRespuestaDto> ConsultarPorIdAsync(
        int idEstudiante,
        CancellationToken cancellationToken);

    /// <summary>
    /// Crea un estudiante y devuelve el identificador generado.
    /// </summary>
    Task<int> CrearAsync(
        EstudianteCrearDto estudiante,
        CancellationToken cancellationToken);

    /// <summary>
    /// Actualiza un estudiante existente.
    /// </summary>
    Task ActualizarAsync(
        int idEstudiante,
        EstudianteActualizarDto estudiante,
        CancellationToken cancellationToken);

    /// <summary>
    /// Elimina un estudiante por su identificador.
    /// </summary>
    Task EliminarAsync(
        int idEstudiante,
        CancellationToken cancellationToken);
}