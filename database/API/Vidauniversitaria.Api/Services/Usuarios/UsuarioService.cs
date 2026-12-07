using Microsoft.EntityFrameworkCore;
using Vidauniversitaria.Api.Data.Scaffold;
using Vidauniversitaria.Api.DTOs.Usuarios;

namespace Vidauniversitaria.Api.Services.Usuarios;

/// <summary>
/// Ejecuta los procedimientos almacenados de usuarios.
/// Las contraseñas solo se envían al procedimiento y nunca se consultan ni se devuelven.
/// </summary>
public sealed class UsuarioService : IUsuarioService
{
    private readonly VidaUniversitariaScaffoldContext _context;

    public UsuarioService(VidaUniversitariaScaffoldContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtiene los datos públicos de todos los usuarios.
    /// </summary>
    public async Task<List<UsuarioRespuestaDto>> ConsultarAsync(CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<UsuarioRespuestaDto>(
                $"EXEC VidaU.sp_Usuario_Consultar")
            .ToListAsync(cancellationToken);
        return resultados;
    }

    /// <summary>
    /// Obtiene los datos públicos de un usuario por su identificador.
    /// </summary>
    public async Task<UsuarioRespuestaDto> ConsultarPorIdAsync(
        int idUsuario,
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<UsuarioRespuestaDto>(
                $"EXEC VidaU.sp_Usuario_ConsultarPorId @idUsuario = {idUsuario}")
            .ToListAsync(cancellationToken);

        return resultados.Single();
    }

    /// <summary>
    /// Crea un usuario y devuelve el identificador generado. El procedimiento procesa la contraseña.
    /// </summary>
    public async Task<int> CrearAsync(
        UsuarioCrearDto usuario,
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<UsuarioCreacionRespuestaDto>(
                $"EXEC VidaU.sp_Usuario_Agregar @idRol = {usuario.IdRol}, @Nombre = {usuario.Nombre}, @Apellidos = {usuario.Apellidos}, @Correo = {usuario.Correo}, @Contrasena = {usuario.Contrasena}")
            .ToListAsync(cancellationToken);

        var resultado = resultados.Single();
        return resultado.IdUsuario;
    }

    /// <summary>
    /// Actualiza un usuario; si no se envía contraseña, conserva la actual.
    /// </summary>
    public async Task ActualizarAsync(
        int idUsuario,
        UsuarioActualizarDto usuario,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Usuario_Actualizar @idUsuario = {idUsuario}, @idRol = {usuario.IdRol}, @Nombre = {usuario.Nombre}, @Apellidos = {usuario.Apellidos}, @Correo = {usuario.Correo}, @Contrasena = {usuario.Contrasena}",
            cancellationToken);
    }

    /// <summary>
    /// Elimina un usuario.
    /// </summary>
    public async Task EliminarAsync(int idUsuario, CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Usuario_Eliminar @idUsuario = {idUsuario}",
            cancellationToken);
    }
}
