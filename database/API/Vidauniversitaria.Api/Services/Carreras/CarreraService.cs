using Microsoft.EntityFrameworkCore;
using Vidauniversitaria.Api.Data.Scaffold;
using Vidauniversitaria.Api.DTOs.Carreras;

namespace Vidauniversitaria.Api.Services.Carreras;

/// <summary>
/// Gestiona carreras ejecutando sus procedimientos almacenados.
/// </summary>
public sealed class CarreraService : ICarreraService
{
    private readonly VidaUniversitariaScaffoldContext _context;

    public CarreraService(VidaUniversitariaScaffoldContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtiene todas las carreras.
    /// </summary>
    public async Task<List<CarreraRespuestaDto>> ConsultarAsync(
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<CarreraRespuestaDto>(
                $"EXEC VidaU.sp_Carrera_Consultar")
            .ToListAsync(cancellationToken);
        return resultados;
    }

    /// <summary>
    /// Obtiene una carrera por su identificador.
    /// </summary>
    public async Task<CarreraRespuestaDto> ConsultarPorIdAsync(
        int idCarrera,
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<CarreraRespuestaDto>(
                $"EXEC VidaU.sp_Carrera_ConsultarPorId @idCarrera = {idCarrera}")
            .ToListAsync(cancellationToken);

        return resultados.Single();
    }

    /// <summary>
    /// Crea una carrera y devuelve el identificador generado.
    /// </summary>
    public async Task<int> CrearAsync(
        CarreraCrearDto carrera,
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<CarreraCreacionRespuestaDto>(
                $"EXEC VidaU.sp_Carrera_Agregar @Nombre = {carrera.Nombre}, @Descripcion = {carrera.Descripcion}")
            .ToListAsync(cancellationToken);

        var resultado = resultados.Single();
        return resultado.IdCarrera;
    }

    /// <summary>
    /// Actualiza una carrera existente.
    /// </summary>
    public async Task ActualizarAsync(
        int idCarrera,
        CarreraActualizarDto carrera,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Carrera_Actualizar @idCarrera = {idCarrera}, @Nombre = {carrera.Nombre}, @Descripcion = {carrera.Descripcion}",
            cancellationToken);
    }

    /// <summary>
    /// Elimina una carrera por su identificador.
    /// </summary>
    public async Task EliminarAsync(
        int idCarrera,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Carrera_Eliminar @idCarrera = {idCarrera}",
            cancellationToken);
    }
}