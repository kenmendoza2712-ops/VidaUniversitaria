using Vidauniversitaria.Api.DTOs.Resennias;

namespace Vidauniversitaria.Api.Services.Resennias;

/// <summary>
/// Define las operaciones disponibles para gestionar reseñas.
/// </summary>
public interface IResenniaService
{
    /// <summary>
    /// Obtiene todas las reseñas.
    /// </summary>
    Task<List<ResenniaRespuestaDto>> ConsultarAsync(
        CancellationToken cancellationToken);

    /// <summary>Obtiene únicamente reseñas visibles y sin datos del estudiante.</summary>
    Task<List<ResenniaPublicaDto>> ConsultarPublicasAsync(CancellationToken cancellationToken);

    /// <summary>Obtiene una reseña solo si está visible, sin datos del estudiante.</summary>
    Task<ResenniaPublicaDto> ConsultarPublicaPorIdAsync(int idResennia, CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene una reseña por su identificador.
    /// </summary>
    Task<ResenniaRespuestaDto> ConsultarPorIdAsync(
        int idResennia,
        CancellationToken cancellationToken);

    /// <summary>
    /// Crea una reseña y devuelve el identificador generado.
    /// </summary>
    Task<int> CrearAsync(
        ResenniaCrearDto resennia,
        CancellationToken cancellationToken);

    /// <summary>
    /// Actualiza una reseña existente.
    /// </summary>
    Task ActualizarAsync(
        int idResennia,
        ResenniaActualizarDto resennia,
        CancellationToken cancellationToken);

    /// <summary>
    /// Elimina una reseña por su identificador.
    /// </summary>
    Task EliminarAsync(
        int idResennia,
        CancellationToken cancellationToken);
}
