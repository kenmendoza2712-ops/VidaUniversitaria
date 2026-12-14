namespace Vidauniversitaria.Api.DTOs.Auth;

/// <summary>
/// Datos públicos del usuario autenticado. Nunca incluye contraseña ni hash.
/// </summary>
public sealed class UsuarioAutenticadoDto
{
    public int IdUsuario { get; set; }
    public string Rol { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
}
