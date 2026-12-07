using Microsoft.EntityFrameworkCore;
using Vidauniversitaria.Api.Data.Scaffold;
using Vidauniversitaria.Api.DTOs.Cursos;

namespace Vidauniversitaria.Api.Services.Cursos;

/// <summary>
/// Gestiona cursos ejecutando sus procedimientos almacenados.
/// </summary>
public sealed class CursoService : ICursoService
{
    private readonly VidaUniversitariaScaffoldContext _context;

    public CursoService(VidaUniversitariaScaffoldContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtiene todos los cursos.
    /// </summary>
    public async Task<List<CursoRespuestaDto>> ConsultarAsync(
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<CursoRespuestaDto>(
                $"EXEC VidaU.sp_Curso_Consultar")
            .ToListAsync(cancellationToken);
        return resultados;
    }

    /// <summary>
    /// Obtiene un curso por su identificador.
    /// </summary>
    public async Task<CursoRespuestaDto> ConsultarPorIdAsync(
        int idCurso,
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<CursoRespuestaDto>(
                $"EXEC VidaU.sp_Curso_ConsultarPorId @idCurso = {idCurso}")
            .ToListAsync(cancellationToken);

        return resultados.Single();
    }

    /// <summary>
    /// Crea un curso y devuelve el identificador generado.
    /// </summary>
    public async Task<int> CrearAsync(
        CursoCrearDto curso,
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<CursoCreacionRespuestaDto>(
                $"EXEC VidaU.sp_Curso_Agregar @Nombre = {curso.Nombre}, @Descripcion = {curso.Descripcion}, @Creditos = {curso.Creditos}")
            .ToListAsync(cancellationToken);

        var resultado = resultados.Single();
        return resultado.IdCurso;
    }

    /// <summary>
    /// Actualiza un curso existente.
    /// </summary>
    public async Task ActualizarAsync(
        int idCurso,
        CursoActualizarDto curso,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Curso_Actualizar @idCurso = {idCurso}, @Nombre = {curso.Nombre}, @Descripcion = {curso.Descripcion}, @Creditos = {curso.Creditos}",
            cancellationToken);
    }

    /// <summary>
    /// Elimina un curso por su identificador.
    /// </summary>
    public async Task EliminarAsync(
        int idCurso,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Curso_Eliminar @idCurso = {idCurso}",
            cancellationToken);
    }
}