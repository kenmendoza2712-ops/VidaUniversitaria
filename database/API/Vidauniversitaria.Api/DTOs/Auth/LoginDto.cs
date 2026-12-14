using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.Auth;

/// <summary>
/// Credenciales recibidas para iniciar sesión.
/// </summary>
public sealed class LoginDto
{
    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Correo { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [StringLength(100)]
    public string Contrasena { get; set; } = string.Empty;
}
