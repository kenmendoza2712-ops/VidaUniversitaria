using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.Auth;

/// <summary>
/// Fila que devuelve VidaU.sp_Auth_Login tras validar las credenciales.
/// Uso interno del servicio: nunca se serializa hacia el cliente.
/// </summary>
public sealed class UsuarioLoginFilaDto
{
    [Column("idUsuario")]
    public int IdUsuario { get; set; }

    [Column("idRol")]
    public int IdRol { get; set; }

    public string Rol { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
}
