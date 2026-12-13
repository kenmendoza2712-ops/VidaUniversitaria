using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.Auth;

/// <summary>
/// Nueva contraseña de otro usuario. Solo lo puede enviar un administrador.
/// </summary>
public sealed class RestablecerContrasenaDto
{
    [Required]
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 8)]
    public string ContrasenaNueva { get; set; } = string.Empty;
}
