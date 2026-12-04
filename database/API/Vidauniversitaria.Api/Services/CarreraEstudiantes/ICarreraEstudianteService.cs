using Vidauniversitaria.Api.DTOs.CarreraEstudiantes;

namespace Vidauniversitaria.Api.Services.CarreraEstudiantes;

/// <summary>
/// Define las operaciones disponibles para gestionar la relación carrera-estudiante.
/// </summary>
public interface ICarreraEstudianteService
{
    /// <summary>
    /// Obtiene las relaciones. Los dos filtros son opcionales.
    /// </summary>
    Task<List<CarreraEstudianteRespuestaDto>> ConsultarAsync(
        int? idCarrera,
        int? idEstudiante,
        CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene una relación por sus dos identificadores.
    /// </summary>
    Task<CarreraEstudianteRespuestaDto> ConsultarPorIdAsync(
        int idCarrera,
        int idEstudiante,
        CancellationToken cancellationToken);

    /// <summary>
    /// Crea la relación entre una carrera y un estudiante.
    /// </summary>
    Task CrearAsync(
        CarreraEstudianteCrearDto relacion,
        CancellationToken cancellationToken);

    /// <summary>
    /// Cambia una relación existente por los nuevos valores.
    /// </summary>
    Task ActualizarAsync(
        int idCarrera,
        int idEstudiante,
        CarreraEstudianteActualizarDto relacion,
        CancellationToken cancellationToken);

    /// <summary>
    /// Elimina una relación por sus dos identificadores.
    /// </summary>
    Task EliminarAsync(
        int idCarrera,
        int idEstudiante,
        CancellationToken cancellationToken);
}