namespace Vidauniversitaria.Api.Security;

/// <summary>
/// Configuración del JWT leída desde user-secrets (nunca desde el código).
/// </summary>
public sealed class JwtOptions
{
    public const string Seccion = "Jwt";

    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int ExpireHours { get; set; } = 8;
}