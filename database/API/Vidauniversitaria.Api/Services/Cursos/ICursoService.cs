using Vidauniversitaria.Api.DTOs.Cursos;

namespace Vidauniversitaria.Api.Services.Cursos;

/// <summary>
/// Define las operaciones disponibles para gestionar cursos.
/// </summary>
public interface ICursoService
{
    /// <summary>
    /// Obtiene todos los cursos.
    /// </summary>
    Task<List<CursoRespuestaDto>> ConsultarAsync(
        CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene un curso por su identificador.
    /// </summary>
    Task<CursoRespuestaDto> ConsultarPorIdAsync(
        int idCurso,
        CancellationToken cancellationToken);

    /// <summary>
    /// Crea un curso y devuelve el identificador generado.
    /// </summary>
    Task<int> CrearAsync(
        CursoCrearDto curso,
        CancellationToken cancellationToken);

    /// <summary>
    /// Actualiza un curso existente.
    /// </summary>
    Task ActualizarAsync(
        int idCurso,
        CursoActualizarDto curso,
        CancellationToken cancellationToken);

    /// <summary>
    /// Elimina un curso por su identificador.
    /// </summary>
    Task EliminarAsync(
        int idCurso,
        CancellationToken cancellationToken);
}