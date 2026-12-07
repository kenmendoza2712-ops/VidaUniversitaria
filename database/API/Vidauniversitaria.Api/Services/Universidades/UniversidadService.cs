using Microsoft.EntityFrameworkCore;
using Vidauniversitaria.Api.Data.Scaffold;
using Vidauniversitaria.Api.DTOs.Universidades;

namespace Vidauniversitaria.Api.Services.Universidades;

/// <summary>
/// Gestiona universidades ejecutando sus procedimientos almacenados.
/// </summary>
public sealed class UniversidadService : IUniversidadService
{
    private readonly VidaUniversitariaScaffoldContext _context;

    public UniversidadService(VidaUniversitariaScaffoldContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtiene todas las universidades.
    /// </summary>
    public async Task<List<UniversidadRespuestaDto>> ConsultarAsync(
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<UniversidadRespuestaDto>(
                $"EXEC VidaU.sp_Universidad_Consultar")
            .ToListAsync(cancellationToken);
        return resultados;
    }

    /// <summary>
    /// Obtiene una universidad por su identificador.
    /// </summary>
    public async Task<UniversidadRespuestaDto> ConsultarPorIdAsync(
        int idUniversidad,
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<UniversidadRespuestaDto>(
                $"EXEC VidaU.sp_Universidad_ConsultarPorId @idUniversidad = {idUniversidad}")
            .ToListAsync(cancellationToken);

        return resultados.Single();
    }

    /// <summary>
    /// Crea una universidad y devuelve el identificador generado.
    /// </summary>
    public async Task<int> CrearAsync(
        UniversidadCrearDto universidad,
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<UniversidadCreacionRespuestaDto>(
                $"EXEC VidaU.sp_Universidad_Agregar @Nombre = {universidad.Nombre}, @Correo = {universidad.Correo}, @Estado = {universidad.Estado}, @Telefono = {universidad.Telefono}")
            .ToListAsync(cancellationToken);

        var resultado = resultados.Single();
        return resultado.IdUniversidad;
    }

    /// <summary>
    /// Actualiza una universidad existente.
    /// </summary>
    public async Task ActualizarAsync(
        int idUniversidad,
        UniversidadActualizarDto universidad,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Universidad_Actualizar @idUniversidad = {idUniversidad}, @Nombre = {universidad.Nombre}, @Correo = {universidad.Correo}, @Estado = {universidad.Estado}, @Telefono = {universidad.Telefono}",
            cancellationToken);
    }

    /// <summary>
    /// Elimina una universidad por su identificador.
    /// </summary>
    public async Task EliminarAsync(
        int idUniversidad,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Universidad_Eliminar @idUniversidad = {idUniversidad}",
            cancellationToken);
    }
}