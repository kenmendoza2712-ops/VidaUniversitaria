using Microsoft.EntityFrameworkCore;
using Vidauniversitaria.Api.Data.Scaffold;
using Vidauniversitaria.Api.DTOs.CarreraCursos;

namespace Vidauniversitaria.Api.Services.CarreraCursos;

/// <summary>
/// Gestiona la relación carrera-curso ejecutando sus procedimientos almacenados.
/// </summary>
public sealed class CarreraCursoService : ICarreraCursoService
{
    private readonly VidaUniversitariaScaffoldContext _context;

    public CarreraCursoService(VidaUniversitariaScaffoldContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtiene las relaciones; los filtros nulos se ignoran.
    /// </summary>
    public async Task<List<CarreraCursoRespuestaDto>> ConsultarAsync(
        int? idCarrera,
        int? idCurso,
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<CarreraCursoRespuestaDto>(
                $"EXEC VidaU.sp_Carrera_Curso_Consultar @idCarrera = {idCarrera}, @idCurso = {idCurso}")
            .ToListAsync(cancellationToken);
        return resultados;
    }

    /// <summary>
    /// Obtiene una relación por sus dos identificadores.
    /// </summary>
    public async Task<CarreraCursoRespuestaDto> ConsultarPorIdAsync(
        int idCarrera,
        int idCurso,
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<CarreraCursoRespuestaDto>(
                $"EXEC VidaU.sp_Carrera_Curso_ConsultarPorId @idCarrera = {idCarrera}, @idCurso = {idCurso}")
            .ToListAsync(cancellationToken);

        return resultados.Single();
    }

    /// <summary>
    /// Crea la relación. El procedimiento no devuelve filas, por eso se usa ExecuteSqlInterpolatedAsync.
    /// </summary>
    public async Task CrearAsync(
        CarreraCursoCrearDto relacion,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Carrera_Curso_Agregar @idCarrera = {relacion.IdCarrera}, @idCurso = {relacion.IdCurso}",
            cancellationToken);
    }

    /// <summary>
    /// Cambia la relación actual (ruta) por los nuevos valores (cuerpo).
    /// </summary>
    public async Task ActualizarAsync(
        int idCarrera,
        int idCurso,
        CarreraCursoActualizarDto relacion,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Carrera_Curso_Actualizar @idCarreraAnterior = {idCarrera}, @idCursoAnterior = {idCurso}, @idCarreraNueva = {relacion.IdCarrera}, @idCursoNuevo = {relacion.IdCurso}",
            cancellationToken);
    }

    /// <summary>
    /// Elimina la relación por sus dos identificadores.
    /// </summary>
    public async Task EliminarAsync(
        int idCarrera,
        int idCurso,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Carrera_Curso_Eliminar @idCarrera = {idCarrera}, @idCurso = {idCurso}",
            cancellationToken);
    }
}