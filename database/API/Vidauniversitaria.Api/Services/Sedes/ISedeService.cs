using Vidauniversitaria.Api.DTOs.Sedes;

namespace Vidauniversitaria.Api.Services.Sedes;

/// <summary>
/// Define las operaciones disponibles para gestionar sedes.
/// </summary>
public interface ISedeService
{
    /// <summary>
    /// Obtiene todas las sedes.
    /// </summary>
    Task<List<SedeRespuestaDto>> ConsultarAsync(
        CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene una sede por su identificador.
    /// </summary>
    Task<SedeRespuestaDto> ConsultarPorIdAsync(
        int idSede,
        CancellationToken cancellationToken);

    /// <summary>
    /// Crea una sede y devuelve el identificador generado.
    /// </summary>
    Task<int> CrearAsync(
        SedeCrearDto sede,
        CancellationToken cancellationToken);

    /// <summary>
    /// Actualiza una sede existente.
    /// </summary>
    Task ActualizarAsync(
        int idSede,
        SedeActualizarDto sede,
        CancellationToken cancellationToken);

    /// <summary>
    /// Elimina una sede por su identificador.
    /// </summary>
    Task EliminarAsync(
        int idSede,
        CancellationToken cancellationToken);
}