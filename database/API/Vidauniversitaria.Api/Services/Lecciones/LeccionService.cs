using Microsoft.EntityFrameworkCore;
using Vidauniversitaria.Api.Data.Scaffold;
using Vidauniversitaria.Api.DTOs.Lecciones;

namespace Vidauniversitaria.Api.Services.Lecciones;

/// <summary>
/// Gestiona lecciones ejecutando sus procedimientos almacenados.
/// </summary>
public sealed class LeccionService : ILeccionService
{
    private readonly VidaUniversitariaScaffoldContext _context;

    public LeccionService(VidaUniversitariaScaffoldContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtiene todas las lecciones.
    /// </summary>
    public async Task<List<LeccionRespuestaDto>> ConsultarAsync(
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<LeccionRespuestaDto>(
                $"EXEC VidaU.sp_Leccion_Consultar")
            .ToListAsync(cancellationToken);
        return resultados;
    }

    /// <summary>
    /// Obtiene una lección por su identificador.
    /// </summary>
    public async Task<LeccionRespuestaDto> ConsultarPorIdAsync(
        int idLeccion,
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<LeccionRespuestaDto>(
                $"EXEC VidaU.sp_Leccion_ConsultarPorId @idLeccion = {idLeccion}")
            .ToListAsync(cancellationToken);

        return resultados.Single();
    }

    /// <summary>
    /// Crea una lección y devuelve el identificador generado.
    /// </summary>
    public async Task<int> CrearAsync(
        LeccionCrearDto leccion,
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<LeccionCreacionRespuestaDto>(
                $"EXEC VidaU.sp_Leccion_Agregar @idCurso = {leccion.IdCurso}, @idProfesor = {leccion.IdProfesor}, @Horario = {leccion.Horario}, @Aula = {leccion.Aula}, @Cupo = {leccion.Cupo}")
            .ToListAsync(cancellationToken);

        var resultado = resultados.Single();
        return resultado.IdLeccion;
    }

    /// <summary>
    /// Actualiza una lección existente.
    /// </summary>
    public async Task ActualizarAsync(
        int idLeccion,
        LeccionActualizarDto leccion,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Leccion_Actualizar @idLeccion = {idLeccion}, @idCurso = {leccion.IdCurso}, @idProfesor = {leccion.IdProfesor}, @Horario = {leccion.Horario}, @Aula = {leccion.Aula}, @Cupo = {leccion.Cupo}",
            cancellationToken);
    }

    /// <summary>
    /// Elimina una lección por su identificador.
    /// </summary>
    public async Task EliminarAsync(
        int idLeccion,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Leccion_Eliminar @idLeccion = {idLeccion}",
            cancellationToken);
    }
}