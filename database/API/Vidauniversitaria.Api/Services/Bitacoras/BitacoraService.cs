using Microsoft.EntityFrameworkCore;
using Vidauniversitaria.Api.Data.Scaffold;
using Vidauniversitaria.Api.DTOs.Bitacoras;

namespace Vidauniversitaria.Api.Services.Bitacoras;

/// <summary>
/// Ejecuta los procedimientos almacenados de bitácora.
/// </summary>
public sealed class BitacoraService : IBitacoraService
{
    private readonly VidaUniversitariaScaffoldContext _context;

    public BitacoraService(VidaUniversitariaScaffoldContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtiene todas las entradas de bitácora.
    /// </summary>
    public async Task<List<BitacoraRespuestaDto>> ConsultarAsync(CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<BitacoraRespuestaDto>(
                $"EXEC VidaU.sp_Bitacora_Consultar")
            .ToListAsync(cancellationToken);
        return resultados;
    }

    /// <summary>
    /// Obtiene una entrada de bitácora por su identificador.
    /// </summary>
    public async Task<BitacoraRespuestaDto> ConsultarPorIdAsync(
        int idBitacora,
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<BitacoraRespuestaDto>(
                $"EXEC VidaU.sp_Bitacora_ConsultarPorId @idBitacora = {idBitacora}")
            .ToListAsync(cancellationToken);

        return resultados.Single();
    }

    /// <summary>
    /// Crea una entrada y devuelve el identificador generado.
    /// </summary>
    public async Task<int> CrearAsync(
        BitacoraCrearDto bitacora,
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<BitacoraCreacionRespuestaDto>(
                $"EXEC VidaU.sp_Bitacora_Agregar @idUsuario = {bitacora.IdUsuario}, @Accion = {bitacora.Accion}, @TablaAfectada = {bitacora.TablaAfectada}, @FechaHora = {bitacora.FechaHora}, @Descripcion = {bitacora.Descripcion}")
            .ToListAsync(cancellationToken);

        var resultado = resultados.Single();
        return resultado.IdBitacora;
    }

    /// <summary>
    /// Actualiza una entrada existente.
    /// </summary>
    public async Task ActualizarAsync(
        int idBitacora,
        BitacoraActualizarDto bitacora,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Bitacora_Actualizar @idBitacora = {idBitacora}, @idUsuario = {bitacora.IdUsuario}, @Accion = {bitacora.Accion}, @TablaAfectada = {bitacora.TablaAfectada}, @FechaHora = {bitacora.FechaHora}, @Descripcion = {bitacora.Descripcion}",
            cancellationToken);
    }

    /// <summary>
    /// Elimina una entrada de bitácora.
    /// </summary>
    public async Task EliminarAsync(int idBitacora, CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Bitacora_Eliminar @idBitacora = {idBitacora}",
            cancellationToken);
    }
}
