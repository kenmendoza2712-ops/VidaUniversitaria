namespace Vidauniversitaria.Api.DTOs.Auth;

/// <summary>
/// Respuesta del inicio de sesión: token JWT y datos públicos del usuario.
/// </summary>
public sealed class LoginRespuestaDto
{
    public string Token { get; set; } = string.Empty;
    public string TipoToken { get; set; } = "Bearer";
    public DateTime ExpiraUtc { get; set; }
    public UsuarioAutenticadoDto Usuario { get; set; } = new();
}
