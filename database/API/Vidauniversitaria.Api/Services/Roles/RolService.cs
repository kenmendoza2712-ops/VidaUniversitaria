using Microsoft.EntityFrameworkCore;
using Vidauniversitaria.Api.Data.Scaffold;
using Vidauniversitaria.Api.DTOs.Roles;

namespace Vidauniversitaria.Api.Services.Roles;

/// <summary>
/// Ejecuta los procedimientos almacenados de roles.
/// </summary>
public sealed class RolService : IRolService
{
    private readonly VidaUniversitariaScaffoldContext _context;

    public RolService(VidaUniversitariaScaffoldContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtiene todos los roles.
    /// </summary>
    public async Task<List<RolRespuestaDto>> ConsultarAsync(CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<RolRespuestaDto>(
                $"EXEC VidaU.sp_Rol_Consultar")
            .ToListAsync(cancellationToken);
        return resultados;
    }

    /// <summary>
    /// Obtiene un rol por su identificador.
    /// </summary>
    public async Task<RolRespuestaDto> ConsultarPorIdAsync(int idRol, CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<RolRespuestaDto>(
                $"EXEC VidaU.sp_Rol_ConsultarPorId @idRol = {idRol}")
            .ToListAsync(cancellationToken);

        return resultados.Single();
    }

    /// <summary>
    /// Crea un rol y devuelve el identificador generado.
    /// </summary>
    public async Task<int> CrearAsync(RolCrearDto rol, CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<RolCreacionRespuestaDto>(
                $"EXEC VidaU.sp_Rol_Agregar @Nombre = {rol.Nombre}, @Descripcion = {rol.Descripcion}")
            .ToListAsync(cancellationToken);

        var resultado = resultados.Single();
        return resultado.IdRol;
    }

    /// <summary>
    /// Actualiza un rol existente.
    /// </summary>
    public async Task ActualizarAsync(
        int idRol,
        RolActualizarDto rol,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Rol_Actualizar @idRol = {idRol}, @Nombre = {rol.Nombre}, @Descripcion = {rol.Descripcion}",
            cancellationToken);
    }

    /// <summary>
    /// Elimina un rol.
    /// </summary>
    public async Task EliminarAsync(int idRol, CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Rol_Eliminar @idRol = {idRol}",
            cancellationToken);
    }
}
