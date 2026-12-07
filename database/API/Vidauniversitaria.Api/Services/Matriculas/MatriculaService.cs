using Microsoft.EntityFrameworkCore;
using Vidauniversitaria.Api.Data.Scaffold;
using Vidauniversitaria.Api.DTOs.Matriculas;

namespace Vidauniversitaria.Api.Services.Matriculas;

/// <summary>
/// Gestiona matrículas ejecutando sus procedimientos almacenados.
/// </summary>
public sealed class MatriculaService : IMatriculaService
{
    private readonly VidaUniversitariaScaffoldContext _context;

    public MatriculaService(VidaUniversitariaScaffoldContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtiene todas las matrículas.
    /// </summary>
    public async Task<List<MatriculaRespuestaDto>> ConsultarAsync(
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<MatriculaRespuestaDto>(
                $"EXEC VidaU.sp_Matricula_Consultar")
            .ToListAsync(cancellationToken);
        return resultados;
    }

    /// <summary>
    /// Obtiene una matrícula por su identificador.
    /// </summary>
    public async Task<MatriculaRespuestaDto> ConsultarPorIdAsync(
        int idMatricula,
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<MatriculaRespuestaDto>(
                $"EXEC VidaU.sp_Matricula_ConsultarPorId @idMatricula = {idMatricula}")
            .ToListAsync(cancellationToken);

        return resultados.Single();
    }

    /// <summary>
    /// Crea una matrícula y devuelve el identificador generado.
    /// </summary>
    public async Task<int> CrearAsync(
        MatriculaCrearDto matricula,
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<MatriculaCreacionRespuestaDto>(
                $"EXEC VidaU.sp_Matricula_Agregar @idEstudiante = {matricula.IdEstudiante}, @FechaMatricula = {matricula.FechaMatricula}, @Estado = {matricula.Estado}")
            .ToListAsync(cancellationToken);

        var resultado = resultados.Single();
        return resultado.IdMatricula;
    }

    /// <summary>
    /// Actualiza una matrícula existente.
    /// </summary>
    public async Task ActualizarAsync(
        int idMatricula,
        MatriculaActualizarDto matricula,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Matricula_Actualizar @idMatricula = {idMatricula}, @idEstudiante = {matricula.IdEstudiante}, @FechaMatricula = {matricula.FechaMatricula}, @Estado = {matricula.Estado}",
            cancellationToken);
    }

    /// <summary>
    /// Elimina una matrícula por su identificador.
    /// </summary>
    public async Task EliminarAsync(
        int idMatricula,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Matricula_Eliminar @idMatricula = {idMatricula}",
            cancellationToken);
    }
}