using Vidauniversitaria.Api.DTOs.Planes;

namespace Vidauniversitaria.Api.Services.Planes;

/// <summary>
/// Define las operaciones disponibles para gestionar planes.
/// </summary>
public interface IPlanService
{
    /// <summary>
    /// Obtiene todos los planes.
    /// </summary>
    Task<List<PlanRespuestaDto>> ConsultarAsync(
        CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene un plan por su identificador.
    /// </summary>
    Task<PlanRespuestaDto> ConsultarPorIdAsync(
        int idPlan,
        CancellationToken cancellationToken);

    /// <summary>
    /// Crea un plan y devuelve el identificador generado.
    /// </summary>
    Task<int> CrearAsync(
        PlanCrearDto plan,
        CancellationToken cancellationToken);

    /// <summary>
    /// Actualiza un plan existente.
    /// </summary>
    Task ActualizarAsync(
        int idPlan,
        PlanActualizarDto plan,
        CancellationToken cancellationToken);

    /// <summary>
    /// Elimina un plan por su identificador.
    /// </summary>
    Task EliminarAsync(
        int idPlan,
        CancellationToken cancellationToken);
}