using Vidauniversitaria.Api.DTOs.Profesores;

namespace Vidauniversitaria.Api.Services.Profesores;

/// <summary>
/// Define las operaciones disponibles para gestionar profesores.
/// </summary>
public interface IProfesorService
{
    /// <summary>
    /// Obtiene todos los profesores.
    /// </summary>
    Task<List<ProfesorRespuestaDto>> ConsultarAsync(
        CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene un profesor por su identificador.
    /// </summary>
    Task<ProfesorRespuestaDto> ConsultarPorIdAsync(
        int idProfesor,
        CancellationToken cancellationToken);

    /// <summary>
    /// Crea un profesor y devuelve el identificador generado.
    /// </summary>
    Task<int> CrearAsync(
        ProfesorCrearDto profesor,
        CancellationToken cancellationToken);

    /// <summary>
    /// Actualiza un profesor existente.
    /// </summary>
    Task ActualizarAsync(
        int idProfesor,
        ProfesorActualizarDto profesor,
        CancellationToken cancellationToken);

    /// <summary>
    /// Elimina un profesor por su identificador.
    /// </summary>
    Task EliminarAsync(
        int idProfesor,
        CancellationToken cancellationToken);
}