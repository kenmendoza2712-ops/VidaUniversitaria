using Vidauniversitaria.Api.DTOs.Suscripciones;

namespace Vidauniversitaria.Api.Services.Suscripciones;

/// <summary>
/// Define las operaciones disponibles para gestionar suscripciones.
/// </summary>
public interface ISuscripcionService
{
    /// <summary>
    /// Obtiene todas las suscripciones.
    /// </summary>
    Task<List<SuscripcionRespuestaDto>> ConsultarAsync(
        CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene una suscripción por su identificador.
    /// </summary>
    Task<SuscripcionRespuestaDto> ConsultarPorIdAsync(
        int idSuscripcion,
        CancellationToken cancellationToken);

    /// <summary>
    /// Crea una suscripción y devuelve el identificador generado.
    /// </summary>
    Task<int> CrearAsync(
        SuscripcionCrearDto suscripcion,
        CancellationToken cancellationToken);

    /// <summary>
    /// Actualiza una suscripción existente.
    /// </summary>
    Task ActualizarAsync(
        int idSuscripcion,
        SuscripcionActualizarDto suscripcion,
        CancellationToken cancellationToken);

    /// <summary>
    /// Elimina una suscripción por su identificador.
    /// </summary>
    Task EliminarAsync(
        int idSuscripcion,
        CancellationToken cancellationToken);
}