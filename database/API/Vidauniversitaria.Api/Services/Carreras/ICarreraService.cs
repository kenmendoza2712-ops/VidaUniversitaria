using Vidauniversitaria.Api.DTOs.Carreras;

namespace Vidauniversitaria.Api.Services.Carreras;

/// <summary>
/// Define las operaciones disponibles para gestionar carreras.
/// </summary>
public interface ICarreraService
{
    /// <summary>
    /// Obtiene todas las carreras.
    /// </summary>
    Task<List<CarreraRespuestaDto>> ConsultarAsync(
        CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene una carrera por su identificador.
    /// </summary>
    Task<CarreraRespuestaDto> ConsultarPorIdAsync(
        int idCarrera,
        CancellationToken cancellationToken);

    /// <summary>
    /// Crea una carrera y devuelve el identificador generado.
    /// </summary>
    Task<int> CrearAsync(
        CarreraCrearDto carrera,
        CancellationToken cancellationToken);

    /// <summary>
    /// Actualiza una carrera existente.
    /// </summary>
    Task ActualizarAsync(
        int idCarrera,
        CarreraActualizarDto carrera,
        CancellationToken cancellationToken);

    /// <summary>
    /// Elimina una carrera por su identificador.
    /// </summary>
    Task EliminarAsync(
        int idCarrera,
        CancellationToken cancellationToken);
}