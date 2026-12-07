using Microsoft.EntityFrameworkCore;
using Vidauniversitaria.Api.Data.Scaffold;
using Vidauniversitaria.Api.DTOs.Profesores;

namespace Vidauniversitaria.Api.Services.Profesores;

/// <summary>
/// Gestiona profesores ejecutando sus procedimientos almacenados.
/// </summary>
public sealed class ProfesorService : IProfesorService
{
    private readonly VidaUniversitariaScaffoldContext _context;

    public ProfesorService(VidaUniversitariaScaffoldContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtiene todos los profesores.
    /// </summary>
    public async Task<List<ProfesorRespuestaDto>> ConsultarAsync(
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<ProfesorRespuestaDto>(
                $"EXEC VidaU.sp_Profesor_Consultar")
            .ToListAsync(cancellationToken);
        return resultados;
    }

    /// <summary>
    /// Obtiene un profesor por su identificador.
    /// </summary>
    public async Task<ProfesorRespuestaDto> ConsultarPorIdAsync(
        int idProfesor,
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<ProfesorRespuestaDto>(
                $"EXEC VidaU.sp_Profesor_ConsultarPorId @idProfesor = {idProfesor}")
            .ToListAsync(cancellationToken);

        return resultados.Single();
    }

    /// <summary>
    /// Crea un profesor y devuelve el identificador generado.
    /// </summary>
    public async Task<int> CrearAsync(
        ProfesorCrearDto profesor,
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<ProfesorCreacionRespuestaDto>(
                $"EXEC VidaU.sp_Profesor_Agregar @Nombre = {profesor.Nombre}, @Apellido = {profesor.Apellido}, @Correo = {profesor.Correo}")
            .ToListAsync(cancellationToken);

        var resultado = resultados.Single();
        return resultado.IdProfesor;
    }

    /// <summary>
    /// Actualiza un profesor existente.
    /// </summary>
    public async Task ActualizarAsync(
        int idProfesor,
        ProfesorActualizarDto profesor,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Profesor_Actualizar @idProfesor = {idProfesor}, @Nombre = {profesor.Nombre}, @Apellido = {profesor.Apellido}, @Correo = {profesor.Correo}",
            cancellationToken);
    }

    /// <summary>
    /// Elimina un profesor por su identificador.
    /// </summary>
    public async Task EliminarAsync(
        int idProfesor,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Profesor_Eliminar @idProfesor = {idProfesor}",
            cancellationToken);
    }
}