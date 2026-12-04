using Vidauniversitaria.Api.DTOs.SedeCarreras;

namespace Vidauniversitaria.Api.Services.SedeCarreras;

/// <summary>
/// Define las operaciones disponibles para gestionar la relación sede-carrera.
/// </summary>
public interface ISedeCarreraService
{
    /// <summary>
    /// Obtiene las relaciones. Los dos filtros son opcionales.
    /// </summary>
    Task<List<SedeCarreraRespuestaDto>> ConsultarAsync(
        int? idSede,
        int? idCarrera,
        CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene una relación por sus dos identificadores.
    /// </summary>
    Task<SedeCarreraRespuestaDto> ConsultarPorIdAsync(
        int idSede,
        int idCarrera,
        CancellationToken cancellationToken);

    /// <summary>
    /// Crea la relación entre una sede y una carrera.
    /// </summary>
    Task CrearAsync(
        SedeCarreraCrearDto relacion,
        CancellationToken cancellationToken);

    /// <summary>
    /// Cambia una relación existente por los nuevos valores.
    /// </summary>
    Task ActualizarAsync(
        int idSede,
        int idCarrera,
        SedeCarreraActualizarDto relacion,
        CancellationToken cancellationToken);

    /// <summary>
    /// Elimina una relación por sus dos identificadores.
    /// </summary>
    Task EliminarAsync(
        int idSede,
        int idCarrera,
        CancellationToken cancellationToken);
}