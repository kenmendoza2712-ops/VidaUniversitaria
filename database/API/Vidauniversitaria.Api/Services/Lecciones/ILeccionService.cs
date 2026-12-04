using Vidauniversitaria.Api.DTOs.Lecciones;

namespace Vidauniversitaria.Api.Services.Lecciones;

/// <summary>
/// Define las operaciones disponibles para gestionar lecciones.
/// </summary>
public interface ILeccionService
{
    /// <summary>
    /// Obtiene todas las lecciones.
    /// </summary>
    Task<List<LeccionRespuestaDto>> ConsultarAsync(
        CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene una lección por su identificador.
    /// </summary>
    Task<LeccionRespuestaDto> ConsultarPorIdAsync(
        int idLeccion,
        CancellationToken cancellationToken);

    /// <summary>
    /// Crea una lección y devuelve el identificador generado.
    /// </summary>
    Task<int> CrearAsync(
        LeccionCrearDto leccion,
        CancellationToken cancellationToken);

    /// <summary>
    /// Actualiza una lección existente.
    /// </summary>
    Task ActualizarAsync(
        int idLeccion,
        LeccionActualizarDto leccion,
        CancellationToken cancellationToken);

    /// <summary>
    /// Elimina una lección por su identificador.
    /// </summary>
    Task EliminarAsync(
        int idLeccion,
        CancellationToken cancellationToken);
}