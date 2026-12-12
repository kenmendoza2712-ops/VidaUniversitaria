using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Vidauniversitaria.Api.Security;

/// <summary>
/// Emite el JWT firmado (HS256). La expiración nunca supera 8 horas.
/// </summary>
public interface ITokenService
{
    /// <param name="duracion">Opcional (pruebas). Si es nula se usa Jwt:ExpireHours. Siempre se limita a 8 h.</param>
    (string Token, DateTime Expira) Generar(
        int idUsuario, string correo, string nombre, string rol, TimeSpan? duracion = null);
}

public sealed class TokenService : ITokenService
{
    private static readonly TimeSpan DuracionMaxima = TimeSpan.FromHours(8);
    private readonly JwtOptions _opciones;

    public TokenService(IOptions<JwtOptions> opciones)
    {
        _opciones = opciones.Value;
    }

    public (string Token, DateTime Expira) Generar(
        int idUsuario, string correo, string nombre, string rol, TimeSpan? duracion = null)
    {
        var vida = duracion ?? TimeSpan.FromHours(Math.Clamp(_opciones.ExpireHours, 1, 8));
        if (vida > DuracionMaxima)
            vida = DuracionMaxima; // máximo del proyecto: 8 h

        var expira = DateTime.UtcNow.Add(vida);

        var claims = new List<Claim>
        {
            new("sub", idUsuario.ToString()),
            new("email", correo),
            new("name", nombre),
            new("role", rol),
            new("jti", Guid.NewGuid().ToString())
        };

        var llave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_opciones.Key));
        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = _opciones.Issuer,
            Audience = _opciones.Audience,
            Expires = expira,
            SigningCredentials = new SigningCredentials(llave, SecurityAlgorithms.HmacSha256)
        };

        var token = new JsonWebTokenHandler().CreateToken(descriptor);
        return (token, expira);
    }
}