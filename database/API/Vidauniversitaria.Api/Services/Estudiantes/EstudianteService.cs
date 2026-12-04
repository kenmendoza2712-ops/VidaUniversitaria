using Microsoft.EntityFrameworkCore;
using Vidauniversitaria.Api.Data.Scaffold;
using Vidauniversitaria.Api.DTOs.Estudiantes;

namespace Vidauniversitaria.Api.Services.Estudiantes;

/// <summary>
/// Gestiona estudiantes ejecutando sus procedimientos almacenados.
/// </summary>
public sealed class EstudianteService : IEstudianteService
{
    private readonly VidaUniversitariaScaffoldContext _context;

    public EstudianteService(VidaUniversitariaScaffoldContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtiene todos los estudiantes.
    /// </summary>
    public async Task<List<EstudianteRespuestaDto>> ConsultarAsync(
        CancellationToken cancellationToken)
    {
        return await _context.Database
            .SqlQuery<EstudianteRespuestaDto>(
                $"EXEC VidaU.sp_Estudiante_Consultar")
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Obtiene un estudiante por su identificador.
    /// </summary>
    public async Task<EstudianteRespuestaDto> ConsultarPorIdAsync(
        int idEstudiante,
        CancellationToken cancellationToken)
    {
        return await _context.Database
            .SqlQuery<EstudianteRespuestaDto>(
                $"EXEC VidaU.sp_Estudiante_ConsultarPorId @idEstudiante = {idEstudiante}")
            .SingleAsync(cancellationToken);
    }

    /// <summary>
    /// Crea un estudiante y devuelve el identificador generado.
    /// </summary>
    public async Task<int> CrearAsync(
        EstudianteCrearDto estudiante,
        CancellationToken cancellationToken)
    {
        var resultado = await _context.Database
            .SqlQuery<EstudianteCreacionRespuestaDto>(
                $"EXEC VidaU.sp_Estudiante_Agregar @idUsuario = {estudiante.IdUsuario}, @Carnet = {estudiante.Carnet}, @Carrera = {estudiante.Carrera}, @AnnoIngreso = {estudiante.AnnoIngreso}")
            .SingleAsync(cancellationToken);

        return resultado.IdEstudiante;
    }

    /// <summary>
    /// Actualiza un estudiante existente.
    /// </summary>
    public async Task ActualizarAsync(
        int idEstudiante,
        EstudianteActualizarDto estudiante,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Estudiante_Actualizar @idEstudiante = {idEstudiante}, @idUsuario = {estudiante.IdUsuario}, @Carnet = {estudiante.Carnet}, @Carrera = {estudiante.Carrera}, @AnnoIngreso = {estudiante.AnnoIngreso}",
            cancellationToken);
    }

    /// <summary>
    /// Elimina un estudiante por su identificador.
    /// </summary>
    public async Task EliminarAsync(
        int idEstudiante,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Estudiante_Eliminar @idEstudiante = {idEstudiante}",
            cancellationToken);
    }
}