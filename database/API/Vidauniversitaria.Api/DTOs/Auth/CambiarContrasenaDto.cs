using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.Auth;

/// <summary>
/// Cambio de la contraseña propia. El usuario se toma del token, no del cuerpo.
/// </summary>
public sealed class CambiarContrasenaDto
{
    [Required]
    [DataType(DataType.Password)]
    [StringLength(100)]
    public string ContrasenaActual { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 8)]
    public string ContrasenaNueva { get; set; } = string.Empty;
}
