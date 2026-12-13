namespace Vidauniversitaria.Api.Services.Auth;

/// <summary>
/// Error esperado de autenticación (credenciales, bloqueo, permisos, validaciones).
/// El filtro del AuthController lo convierte en una respuesta HTTP con ProblemDetails.
/// </summary>
public sealed class AuthException : Exception
{
    public int StatusCode { get; }
    public string Titulo { get; }

    public AuthException(int statusCode, string titulo, string detalle)
        : base(detalle)
    {
        StatusCode = statusCode;
        Titulo = titulo;
    }
}
