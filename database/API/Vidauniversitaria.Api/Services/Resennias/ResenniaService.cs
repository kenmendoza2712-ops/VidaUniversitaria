using Microsoft.EntityFrameworkCore;
using Vidauniversitaria.Api.Data.Scaffold;
using Vidauniversitaria.Api.DTOs.Resennias;

namespace Vidauniversitaria.Api.Services.Resennias;

/// <summary>
/// Gestiona reseñas ejecutando sus procedimientos almacenados.
/// </summary>
public sealed class ResenniaService : IResenniaService
{
    private readonly VidaUniversitariaScaffoldContext _context;

    public ResenniaService(VidaUniversitariaScaffoldContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtiene todas las reseñas.
    /// </summary>
    public async Task<List<ResenniaRespuestaDto>> ConsultarAsync(
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<ResenniaRespuestaDto>(
                $"EXEC VidaU.sp_Resennia_Consultar")
            .ToListAsync(cancellationToken);
        return resultados;
    }

    public Task<List<ResenniaPublicaDto>> ConsultarPublicasAsync(CancellationToken cancellationToken) =>
        _context.Database.SqlQuery<ResenniaPublicaDto>(
            $"EXEC VidaU.sp_Resennia_ConsultarPublicas")
            .ToListAsync(cancellationToken);

    public async Task<ResenniaPublicaDto?> ConsultarPublicaPorIdAsync(
        int idResennia, CancellationToken cancellationToken)
    {
        var resultados = await _context.Database.SqlQuery<ResenniaPublicaDto>(
                $"EXEC VidaU.sp_Resennia_ConsultarPublicaPorId @idResennia = {idResennia}")
            .ToListAsync(cancellationToken);
        return resultados.SingleOrDefault();
    }

    /// <summary>
    /// Obtiene una reseña por su identificador.
    /// </summary>
    public async Task<ResenniaRespuestaDto> ConsultarPorIdAsync(
        int idResennia,
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<ResenniaRespuestaDto>(
                $"EXEC VidaU.sp_Resennia_ConsultarPorId @idResennia = {idResennia}")
            .ToListAsync(cancellationToken);

        return resultados.Single();
    }

    /// <summary>
    /// Crea una reseña y devuelve el identificador generado.
    /// </summary>
    public async Task<int> CrearAsync(
        ResenniaCrearDto resennia,
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<ResenniaCreacionRespuestaDto>(
                $"EXEC VidaU.sp_Resennia_Agregar @idLeccion = {resennia.IdLeccion}, @idEstudiante = {resennia.IdEstudiante}, @Estado = {resennia.Estado}, @EsAnonima = {resennia.EsAnonima}, @FechaResennia = {resennia.FechaResennia}")
            .ToListAsync(cancellationToken);

        var resultado = resultados.Single();
        return resultado.IdResennia;
    }

    /// <summary>
    /// Actualiza una reseña existente.
    /// </summary>
    public async Task ActualizarAsync(
        int idResennia,
        ResenniaActualizarDto resennia,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Resennia_Actualizar @idResennia = {idResennia}, @idLeccion = {resennia.IdLeccion}, @idEstudiante = {resennia.IdEstudiante}, @Estado = {resennia.Estado}, @EsAnonima = {resennia.EsAnonima}, @FechaResennia = {resennia.FechaResennia}",
            cancellationToken);
    }

    /// <summary>
    /// Elimina una reseña por su identificador.
    /// </summary>
    public async Task EliminarAsync(
        int idResennia,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Resennia_Eliminar @idResennia = {idResennia}",
            cancellationToken);
    }
}
