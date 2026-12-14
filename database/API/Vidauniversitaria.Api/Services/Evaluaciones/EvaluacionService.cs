using Microsoft.EntityFrameworkCore;
using Vidauniversitaria.Api.Data.Scaffold;
using Vidauniversitaria.Api.DTOs.Evaluaciones;

namespace Vidauniversitaria.Api.Services.Evaluaciones;

/// <summary>
/// Gestiona evaluaciones ejecutando sus procedimientos almacenados.
/// </summary>
public sealed class EvaluacionService : IEvaluacionService
{
    private readonly VidaUniversitariaScaffoldContext _context;

    public EvaluacionService(VidaUniversitariaScaffoldContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtiene las evaluaciones. Si idResennia es nulo, devuelve todas.
    /// </summary>
    public async Task<List<EvaluacionRespuestaDto>> ConsultarAsync(
        int? idResennia,
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<EvaluacionRespuestaDto>(
                $"EXEC VidaU.sp_Evaluacion_Consultar @idResennia = {idResennia}")
            .ToListAsync(cancellationToken);
        return resultados;
    }

    public Task<List<EvaluacionRespuestaDto>> ConsultarPublicasAsync(
        int? idResennia,
        CancellationToken cancellationToken) => _context.Database
        .SqlQuery<EvaluacionRespuestaDto>(
            $"EXEC VidaU.sp_Evaluacion_ConsultarPublicas @idResennia = {idResennia}")
        .ToListAsync(cancellationToken);

    /// <summary>
    /// Obtiene una evaluación por su identificador.
    /// </summary>
    public async Task<EvaluacionRespuestaDto> ConsultarPorIdAsync(
        int idEvaluacion,
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<EvaluacionRespuestaDto>(
                $"EXEC VidaU.sp_Evaluacion_ConsultarPorId @idEvaluacion = {idEvaluacion}")
            .ToListAsync(cancellationToken);

        return resultados.Single();
    }

    /// <summary>
    /// Crea una evaluación y devuelve el identificador generado.
    /// </summary>
    public async Task<int> CrearAsync(
        EvaluacionCrearDto evaluacion,
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<EvaluacionCreacionRespuestaDto>(
                $"EXEC VidaU.sp_Evaluacion_Agregar @idResennia = {evaluacion.IdResennia}, @Calificacion = {evaluacion.Calificacion}, @Comentario = {evaluacion.Comentario}")
            .ToListAsync(cancellationToken);

        var resultado = resultados.Single();
        return resultado.IdEvaluacion;
    }

    /// <summary>
    /// Actualiza una evaluación existente.
    /// </summary>
    public async Task ActualizarAsync(
        int idEvaluacion,
        EvaluacionActualizarDto evaluacion,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Evaluacion_Actualizar @idEvaluacion = {idEvaluacion}, @idResennia = {evaluacion.IdResennia}, @Calificacion = {evaluacion.Calificacion}, @Comentario = {evaluacion.Comentario}",
            cancellationToken);
    }

    /// <summary>
    /// Elimina una evaluación por su identificador.
    /// </summary>
    public async Task EliminarAsync(
        int idEvaluacion,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Evaluacion_Eliminar @idEvaluacion = {idEvaluacion}",
            cancellationToken);
    }
}
