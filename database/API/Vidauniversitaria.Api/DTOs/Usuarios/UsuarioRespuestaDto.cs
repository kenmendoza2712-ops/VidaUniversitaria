using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.Usuarios;

/// <summary>
/// Representa los datos públicos de un usuario devueltos por SQL Server.
/// Nunca incluye la contraseña ni su hash.
/// </summary>
public sealed class UsuarioRespuestaDto
{
    [Column("idUsuario")]
    public int IdUsuario { get; set; }

    [Column("idRol")]
    public int IdRol { get; set; }

    public string Nombre { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
}
