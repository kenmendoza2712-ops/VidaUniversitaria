using Vidauniversitaria.Api.DTOs.Matriculas;

namespace Vidauniversitaria.Api.Services.Matriculas;

/// <summary>
/// Define las operaciones disponibles para gestionar matrículas.
/// </summary>
public interface IMatriculaService
{
    /// <summary>
    /// Obtiene todas las matrículas.
    /// </summary>
    Task<List<MatriculaRespuestaDto>> ConsultarAsync(
        CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene una matrícula por su identificador.
    /// </summary>
    Task<MatriculaRespuestaDto> ConsultarPorIdAsync(
        int idMatricula,
        CancellationToken cancellationToken);

    /// <summary>
    /// Crea una matrícula y devuelve el identificador generado.
    /// </summary>
    Task<int> CrearAsync(
        MatriculaCrearDto matricula,
        CancellationToken cancellationToken);

    /// <summary>
    /// Actualiza una matrícula existente.
    /// </summary>
    Task ActualizarAsync(
        int idMatricula,
        MatriculaActualizarDto matricula,
        CancellationToken cancellationToken);

    /// <summary>
    /// Elimina una matrícula por su identificador.
    /// </summary>
    Task EliminarAsync(
        int idMatricula,
        CancellationToken cancellationToken);
}