using Microsoft.Data.SqlClient;
using System.Data;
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
    private static readonly Dictionary<int, (int Estado, string Titulo, string Detalle)> Errores = new()
    {
        [50030] = (StatusCodes.Status401Unauthorized, "Credenciales inválidas", "El correo o la contraseña no son correctos."),
        [50031] = (StatusCodes.Status429TooManyRequests, "Cuenta bloqueada temporalmente", "Se alcanzó el límite de intentos. Inténtalo más tarde."),
        [50032] = (StatusCodes.Status400BadRequest, "Contraseña actual incorrecta", "La contraseña actual proporcionada no es correcta."),
        [50033] = (StatusCodes.Status403Forbidden, "Sin permisos de administrador", "No tienes permisos para realizar esta operación."),
        [50013] = (StatusCodes.Status404NotFound, "Usuario no encontrado", "No existe el usuario indicado."),
        [50001] = (StatusCodes.Status409Conflict, "Registro duplicado", "Ya existe un usuario con esos datos."),
        [50011] = (StatusCodes.Status400BadRequest, "Datos no válidos", "El rol indicado no existe."),
        [50014] = (StatusCodes.Status400BadRequest, "Datos no válidos", "El año de ingreso no es válido."),
        [50020] = (StatusCodes.Status400BadRequest, "Datos no válidos", "La carrera indicada no existe."),
        [50028] = (StatusCodes.Status400BadRequest, "Datos no válidos", "La contraseña debe tener al menos 8 caracteres."),
        [50029] = (StatusCodes.Status400BadRequest, "Datos no válidos", "Para crear el perfil estudiantil debes enviar carnet, carrera y año de ingreso."),
        [50035] = (StatusCodes.Status400BadRequest, "Datos no válidos", "La nueva contraseña debe ser distinta de la actual."),
        [50036] = (StatusCodes.Status400BadRequest, "Datos no válidos", "El correo no tiene un formato válido."),
        [50037] = (StatusCodes.Status400BadRequest, "Datos no válidos", "El nombre y los apellidos son obligatorios.")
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
        }, rolPublicoPuedeFaltar: true);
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
            var conexion = _context.Database.GetDbConnection();
            var abrirConexion = conexion.State != ConnectionState.Open;
            if (abrirConexion)
            {
                await conexion.OpenAsync(cancellationToken);
            }

            try
            {
                await using var comando = conexion.CreateCommand();
                comando.CommandText = "VidaU.sp_Auth_ObtenerPerfil";
                comando.CommandType = CommandType.StoredProcedure;
                var parametro = comando.CreateParameter();
                parametro.ParameterName = "@idUsuario";
                parametro.DbType = DbType.Int32;
                parametro.Value = idUsuario;
                comando.Parameters.Add(parametro);

                await using var lector = await comando.ExecuteReaderAsync(cancellationToken);
                if (!await lector.ReadAsync(cancellationToken))
                {
                    throw new AuthException(
                        StatusCodes.Status404NotFound,
                        "Usuario no encontrado",
                        "El usuario indicado no existe.");
                }

                var perfil = new PerfilRespuestaDto
                {
                    IdUsuario = lector.GetInt32(0),
                    Nombre = lector.GetString(1),
                    Apellidos = lector.GetString(2),
                    Correo = lector.GetString(3),
                    IdRol = lector.GetInt32(4),
                    Rol = lector.GetString(5),
                    IdEstudiante = lector.IsDBNull(6) ? null : lector.GetInt32(6),
                    Carnet = lector.IsDBNull(7) ? null : lector.GetString(7),
                    CarreraEstudiante = lector.IsDBNull(8) ? null : lector.GetString(8),
                    AnnoIngreso = lector.IsDBNull(9) ? null : lector.GetInt32(9)
                };

                if (await lector.NextResultAsync(cancellationToken))
                {
                    while (await lector.ReadAsync(cancellationToken))
                    {
                        perfil.Ubicaciones.Add(new PerfilUbicacionDto
                        {
                            IdUniversidad = lector.GetInt32(0),
                            Universidad = lector.GetString(1),
                            EstadoUniversidad = lector.GetString(2),
                            IdSede = lector.GetInt32(3),
                            Sede = lector.GetString(4),
                            IdCarrera = lector.GetInt32(5),
                            Carrera = lector.GetString(6),
                            SuscripcionVigente = lector.GetInt32(7) != 0
                        });
                    }
                }

                return perfil;
            }
            finally
            {
                if (abrirConexion)
                {
                    await conexion.CloseAsync();
                }
            }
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

    private static async Task<T> EjecutarAsync<T>(Func<Task<T>> accion, bool rolPublicoPuedeFaltar = false)
    {
        try
        {
            return await accion();
        }
        catch (Exception ex)
        {
            var traducida = Traducir(ex, rolPublicoPuedeFaltar);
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
    private static AuthException? Traducir(Exception exception, bool rolPublicoPuedeFaltar = false)
    {
        if (exception is AuthException)
        {
            return null;
        }

        for (Exception? actual = exception; actual is not null; actual = actual.InnerException)
        {
            if (actual is SqlException sql && Errores.TryGetValue(sql.Number, out var info))
            {
                if (sql.Number == 50011 && rolPublicoPuedeFaltar)
                {
                    return new AuthException(
                        StatusCodes.Status500InternalServerError,
                        "Configuración incompleta",
                        "No está configurado el rol público de estudiante en la base de datos.");
                }

                return new AuthException(info.Estado, info.Titulo, info.Detalle);
            }
        }

        return null;
    }
}
