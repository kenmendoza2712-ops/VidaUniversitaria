using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Vidauniversitaria.Api.Data.Scaffold;
using Vidauniversitaria.Api.DTOs.Auth;
using Vidauniversitaria.Api.Security;

namespace Vidauniversitaria.Api.Services.Auth;

/// <summary>
/// Ejecuta los procedimientos de autenticación y emite el JWT tras un login válido.
/// Las contraseñas solo se envían al procedimiento: nunca se consultan, registran ni devuelven.
/// El identificador del usuario llega siempre desde el token (lo resuelve el controlador).
/// </summary>
public sealed class AuthService : IAuthService
{
    // Errores THROW de los procedimientos y su respuesta HTTP.
    private static readonly Dictionary<int, (int Estado, string Titulo)> Errores = new()
    {
        [50030] = (StatusCodes.Status401Unauthorized, "Credenciales inválidas"),
        [50031] = (StatusCodes.Status429TooManyRequests, "Cuenta bloqueada temporalmente"),
        [50032] = (StatusCodes.Status400BadRequest, "Contraseña actual incorrecta"),
        [50033] = (StatusCodes.Status403Forbidden, "Sin permisos de administrador"),
        [50013] = (StatusCodes.Status404NotFound, "Usuario no encontrado"),
        [50001] = (StatusCodes.Status409Conflict, "Registro duplicado"),
        [50011] = (StatusCodes.Status400BadRequest, "Datos no válidos"),
        [50014] = (StatusCodes.Status400BadRequest, "Datos no válidos"),
        [50020] = (StatusCodes.Status400BadRequest, "Datos no válidos"),
        [50028] = (StatusCodes.Status400BadRequest, "Datos no válidos"),
        [50029] = (StatusCodes.Status400BadRequest, "Datos no válidos"),
        [50035] = (StatusCodes.Status400BadRequest, "Datos no válidos"),
        [50036] = (StatusCodes.Status400BadRequest, "Datos no válidos"),
        [50037] = (StatusCodes.Status400BadRequest, "Datos no válidos")
    };

    private readonly VidaUniversitariaScaffoldContext _context;
    private readonly ITokenService _tokens;

    public AuthService(VidaUniversitariaScaffoldContext context, ITokenService tokens)
    {
        _context = context;
        _tokens = tokens;
    }

    /// <summary>
    /// Valida las credenciales con VidaU.sp_Auth_Login y genera el token.
    /// </summary>
    public Task<LoginRespuestaDto> LoginAsync(LoginDto credenciales, CancellationToken cancellationToken)
    {
        return EjecutarAsync(async () =>
        {
            var filas = await _context.Database
                .SqlQuery<UsuarioLoginFilaDto>(
                    $"EXEC VidaU.sp_Auth_Login @Correo = {credenciales.Correo}, @Contrasena = {credenciales.Contrasena}")
                .ToListAsync(cancellationToken);

            var usuario = filas.FirstOrDefault()
                ?? throw new AuthException(
                    StatusCodes.Status401Unauthorized,
                    "Credenciales inválidas",
                    "Correo o contraseña incorrectos.");

            var (token, expira) = _tokens.Generar(usuario.IdUsuario, usuario.Correo, $"{usuario.Nombre} {usuario.Apellidos}", usuario.Rol);

            return new LoginRespuestaDto
            {
                Token = token,
                TipoToken = "Bearer",
                ExpiraUtc = DateTime.SpecifyKind(expira, DateTimeKind.Utc),
                Usuario = new UsuarioAutenticadoDto
                {
                    IdUsuario = usuario.IdUsuario,
                    Rol = usuario.Rol,
                    Nombre = usuario.Nombre,
                    Apellidos = usuario.Apellidos,
                    Correo = usuario.Correo
                }
            };
        });
    }

    /// <summary>
    /// Registro público: el procedimiento asigna siempre el rol Estudiante.
    /// </summary>
    public Task<RegistroRespuestaDto> RegistrarAsync(RegistroDto registro, CancellationToken cancellationToken)
    {
        return EjecutarAsync(async () =>
        {
            var filas = await _context.Database
                .SqlQuery<RegistroRespuestaDto>(
                    $"EXEC VidaU.sp_Auth_RegistrarUsuario @Nombre = {registro.Nombre}, @Apellidos = {registro.Apellidos}, @Correo = {registro.Correo}, @Contrasena = {registro.Contrasena}, @Carnet = {registro.Carnet}, @idCarrera = {registro.IdCarrera}, @AnnoIngreso = {registro.AnnoIngreso}")
                .ToListAsync(cancellationToken);

            return filas.Single();
        });
    }

    /// <summary>
    /// Registra el cierre de sesión en la bitácora. El token sigue siendo válido hasta que expire.
    /// </summary>
    public Task LogoutAsync(int idUsuario, CancellationToken cancellationToken)
    {
        return EjecutarSinResultadoAsync(() => _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Auth_Logout @idUsuario = {idUsuario}",
            cancellationToken));
    }

    public Task<PerfilRespuestaDto> ObtenerPerfilAsync(int idUsuario, CancellationToken cancellationToken)
    {
        return EjecutarAsync(async () =>
        {
            var filas = await _context.Database
                .SqlQuery<PerfilRespuestaDto>(
                    $"EXEC VidaU.sp_Auth_ObtenerPerfil @idUsuario = {idUsuario}")
                .ToListAsync(cancellationToken);

            return filas.FirstOrDefault()
                ?? throw new AuthException(
                    StatusCodes.Status404NotFound,
                    "Usuario no encontrado",
                    "El usuario indicado no existe.");
        });
    }

    public Task<List<HistorialRespuestaDto>> ConsultarHistorialAsync(
        int idUsuario,
        int top,
        CancellationToken cancellationToken)
    {
        return EjecutarAsync(() => _context.Database
            .SqlQuery<HistorialRespuestaDto>(
                $"EXEC VidaU.sp_Auth_ConsultarHistorial @idUsuario = {idUsuario}, @Top = {top}")
            .ToListAsync(cancellationToken));
    }

    public Task CambiarContrasenaAsync(int idUsuario, CambiarContrasenaDto datos, CancellationToken cancellationToken)
    {
        return EjecutarSinResultadoAsync(() => _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Auth_CambiarContrasena @idUsuario = {idUsuario}, @ContrasenaActual = {datos.ContrasenaActual}, @ContrasenaNueva = {datos.ContrasenaNueva}",
            cancellationToken));
    }

    public Task CambiarRolAsync(
        int idUsuarioAdmin,
        int idUsuarioObjetivo,
        int idRolNuevo,
        CancellationToken cancellationToken)
    {
        return EjecutarSinResultadoAsync(() => _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Auth_CambiarRol @idUsuarioAdmin = {idUsuarioAdmin}, @idUsuarioObjetivo = {idUsuarioObjetivo}, @idRolNuevo = {idRolNuevo}",
            cancellationToken));
    }

    public Task RestablecerContrasenaAsync(
        int idUsuarioAdmin,
        int idUsuarioObjetivo,
        string contrasenaNueva,
        CancellationToken cancellationToken)
    {
        return EjecutarSinResultadoAsync(() => _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Auth_RestablecerContrasena @idUsuarioAdmin = {idUsuarioAdmin}, @idUsuarioObjetivo = {idUsuarioObjetivo}, @ContrasenaNueva = {contrasenaNueva}",
            cancellationToken));
    }

    private static async Task<T> EjecutarAsync<T>(Func<Task<T>> accion)
    {
        try
        {
            return await accion();
        }
        catch (Exception ex)
        {
            var traducida = Traducir(ex);
            if (traducida is not null)
            {
                throw traducida;
            }

            throw; // conserva la traza original
        }
    }

    private static async Task EjecutarSinResultadoAsync(Func<Task> accion)
    {
        try
        {
            await accion();
        }
        catch (Exception ex)
        {
            var traducida = Traducir(ex);
            if (traducida is not null)
            {
                throw traducida;
            }

            throw; // conserva la traza original
        }
    }

    /// <summary>
    /// Convierte los errores esperados de los procedimientos en AuthException.
    /// Los demás errores se propagan sin cambios.
    /// </summary>
    private static AuthException? Traducir(Exception exception)
    {
        if (exception is AuthException)
        {
            return null;
        }

        for (Exception? actual = exception; actual is not null; actual = actual.InnerException)
        {
            if (actual is SqlException sql && Errores.TryGetValue(sql.Number, out var info))
            {
                return new AuthException(info.Estado, info.Titulo, sql.Message);
            }
        }

        return null;
    }
}
