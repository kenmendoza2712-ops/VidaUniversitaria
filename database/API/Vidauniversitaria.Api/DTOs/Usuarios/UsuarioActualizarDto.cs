using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.Usuarios;

/// <summary>
/// Datos para actualizar un usuario. Si Contrasena es null, el procedimiento conserva la actual.
/// </summary>
public sealed class UsuarioActualizarDto
{
    [Range(1, int.MaxValue)]
    public int IdRol { get; set; }

    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Apellidos { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Correo { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [StringLength(100)]
    public string? Contrasena { get; set; }
}
