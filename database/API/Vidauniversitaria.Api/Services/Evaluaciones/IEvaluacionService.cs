using Vidauniversitaria.Api.DTOs.Evaluaciones;

namespace Vidauniversitaria.Api.Services.Evaluaciones;

/// <summary>
/// Define las operaciones disponibles para gestionar evaluaciones.
/// </summary>
public interface IEvaluacionService
{
    /// <summary>
    /// Obtiene las evaluaciones. Si se indica idResennia, solo las de esa reseña.
    /// </summary>
    Task<List<EvaluacionRespuestaDto>> ConsultarAsync(
        int? idResennia,
        CancellationToken cancellationToken);

    /// <summary>Consulta evaluaciones asociadas únicamente a reseñas visibles.</summary>
    Task<List<EvaluacionRespuestaDto>> ConsultarPublicasAsync(
        int? idResennia,
        CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene una evaluación por su identificador.
    /// </summary>
    Task<EvaluacionRespuestaDto> ConsultarPorIdAsync(
        int idEvaluacion,
        CancellationToken cancellationToken);

    /// <summary>
    /// Crea una evaluación y devuelve el identificador generado.
    /// </summary>
    Task<int> CrearAsync(
        EvaluacionCrearDto evaluacion,
        CancellationToken cancellationToken);

    /// <summary>
    /// Actualiza una evaluación existente.
    /// </summary>
    Task ActualizarAsync(
        int idEvaluacion,
        EvaluacionActualizarDto evaluacion,
        CancellationToken cancellationToken);

    /// <summary>
    /// Elimina una evaluación por su identificador.
    /// </summary>
    Task EliminarAsync(
        int idEvaluacion,
        CancellationToken cancellationToken);
}
