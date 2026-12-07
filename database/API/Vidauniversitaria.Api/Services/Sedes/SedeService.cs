using Microsoft.EntityFrameworkCore;
using Vidauniversitaria.Api.Data.Scaffold;
using Vidauniversitaria.Api.DTOs.Sedes;

namespace Vidauniversitaria.Api.Services.Sedes;

/// <summary>
/// Gestiona sedes ejecutando sus procedimientos almacenados.
/// </summary>
public sealed class SedeService : ISedeService
{
    private readonly VidaUniversitariaScaffoldContext _context;

    public SedeService(VidaUniversitariaScaffoldContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtiene todas las sedes.
    /// </summary>
    public async Task<List<SedeRespuestaDto>> ConsultarAsync(
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<SedeRespuestaDto>(
                $"EXEC VidaU.sp_Sede_Consultar")
            .ToListAsync(cancellationToken);
        return resultados;
    }

    /// <summary>
    /// Obtiene una sede por su identificador.
    /// </summary>
    public async Task<SedeRespuestaDto> ConsultarPorIdAsync(
        int idSede,
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<SedeRespuestaDto>(
                $"EXEC VidaU.sp_Sede_ConsultarPorId @idSede = {idSede}")
            .ToListAsync(cancellationToken);

        return resultados.Single();
    }

    /// <summary>
    /// Crea una sede y devuelve el identificador generado.
    /// </summary>
    public async Task<int> CrearAsync(
        SedeCrearDto sede,
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<SedeCreacionRespuestaDto>(
                $"EXEC VidaU.sp_Sede_Agregar @idUniversidad = {sede.IdUniversidad}, @Nombre = {sede.Nombre}, @Estado = {sede.Estado}, @Direccion = {sede.Direccion}")
            .ToListAsync(cancellationToken);

        var resultado = resultados.Single();
        return resultado.IdSede;
    }

    /// <summary>
    /// Actualiza una sede existente.
    /// </summary>
    public async Task ActualizarAsync(
        int idSede,
        SedeActualizarDto sede,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Sede_Actualizar @idSede = {idSede}, @idUniversidad = {sede.IdUniversidad}, @Nombre = {sede.Nombre}, @Estado = {sede.Estado}, @Direccion = {sede.Direccion}",
            cancellationToken);
    }

    /// <summary>
    /// Elimina una sede por su identificador.
    /// </summary>
    public async Task EliminarAsync(
        int idSede,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Sede_Eliminar @idSede = {idSede}",
            cancellationToken);
    }
}