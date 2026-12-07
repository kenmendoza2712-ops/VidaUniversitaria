using Microsoft.EntityFrameworkCore;
using Vidauniversitaria.Api.Data.Scaffold;
using Vidauniversitaria.Api.DTOs.CarreraEstudiantes;

namespace Vidauniversitaria.Api.Services.CarreraEstudiantes;

/// <summary>
/// Gestiona la relación carrera-estudiante ejecutando sus procedimientos almacenados.
/// </summary>
public sealed class CarreraEstudianteService : ICarreraEstudianteService
{
    private readonly VidaUniversitariaScaffoldContext _context;

    public CarreraEstudianteService(VidaUniversitariaScaffoldContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtiene las relaciones; los filtros nulos se ignoran.
    /// </summary>
    public async Task<List<CarreraEstudianteRespuestaDto>> ConsultarAsync(
        int? idCarrera,
        int? idEstudiante,
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<CarreraEstudianteRespuestaDto>(
                $"EXEC VidaU.sp_Carrera_Estudiante_Consultar @idCarrera = {idCarrera}, @idEstudiante = {idEstudiante}")
            .ToListAsync(cancellationToken);
        return resultados;
    }

    /// <summary>
    /// Obtiene una relación por sus dos identificadores.
    /// </summary>
    public async Task<CarreraEstudianteRespuestaDto> ConsultarPorIdAsync(
        int idCarrera,
        int idEstudiante,
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<CarreraEstudianteRespuestaDto>(
                $"EXEC VidaU.sp_Carrera_Estudiante_ConsultarPorId @idCarrera = {idCarrera}, @idEstudiante = {idEstudiante}")
            .ToListAsync(cancellationToken);

        return resultados.Single();
    }

    /// <summary>
    /// Crea la relación. El procedimiento no devuelve filas, por eso se usa ExecuteSqlInterpolatedAsync.
    /// </summary>
    public async Task CrearAsync(
        CarreraEstudianteCrearDto relacion,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Carrera_Estudiante_Agregar @idCarrera = {relacion.IdCarrera}, @idEstudiante = {relacion.IdEstudiante}",
            cancellationToken);
    }

    /// <summary>
    /// Cambia la relación actual (ruta) por los nuevos valores (cuerpo).
    /// </summary>
    public async Task ActualizarAsync(
        int idCarrera,
        int idEstudiante,
        CarreraEstudianteActualizarDto relacion,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Carrera_Estudiante_Actualizar @idCarreraAnterior = {idCarrera}, @idEstudianteAnterior = {idEstudiante}, @idCarreraNueva = {relacion.IdCarrera}, @idEstudianteNuevo = {relacion.IdEstudiante}",
            cancellationToken);
    }

    /// <summary>
    /// Elimina la relación por sus dos identificadores.
    /// </summary>
    public async Task EliminarAsync(
        int idCarrera,
        int idEstudiante,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Carrera_Estudiante_Eliminar @idCarrera = {idCarrera}, @idEstudiante = {idEstudiante}",
            cancellationToken);
    }
}