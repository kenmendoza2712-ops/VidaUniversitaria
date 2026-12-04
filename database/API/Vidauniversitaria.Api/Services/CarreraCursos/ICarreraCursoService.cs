using Vidauniversitaria.Api.DTOs.CarreraCursos;

namespace Vidauniversitaria.Api.Services.CarreraCursos;

/// <summary>
/// Define las operaciones disponibles para gestionar la relación carrera-curso.
/// </summary>
public interface ICarreraCursoService
{
    /// <summary>
    /// Obtiene las relaciones. Los dos filtros son opcionales.
    /// </summary>
    Task<List<CarreraCursoRespuestaDto>> ConsultarAsync(
        int? idCarrera,
        int? idCurso,
        CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene una relación por sus dos identificadores.
    /// </summary>
    Task<CarreraCursoRespuestaDto> ConsultarPorIdAsync(
        int idCarrera,
        int idCurso,
        CancellationToken cancellationToken);

    /// <summary>
    /// Crea la relación entre una carrera y un curso.
    /// </summary>
    Task CrearAsync(
        CarreraCursoCrearDto relacion,
        CancellationToken cancellationToken);

    /// <summary>
    /// Cambia una relación existente por los nuevos valores.
    /// </summary>
    Task ActualizarAsync(
        int idCarrera,
        int idCurso,
        CarreraCursoActualizarDto relacion,
        CancellationToken cancellationToken);

    /// <summary>
    /// Elimina una relación por sus dos identificadores.
    /// </summary>
    Task EliminarAsync(
        int idCarrera,
        int idCurso,
        CancellationToken cancellationToken);
}