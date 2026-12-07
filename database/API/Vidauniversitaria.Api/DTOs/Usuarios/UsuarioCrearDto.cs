using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.Usuarios;

/// <summary>
/// Datos recibidos para crear un usuario. La contraseña se procesa en el procedimiento almacenado.
/// </summary>
public sealed class UsuarioCrearDto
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

    [Required]
    [DataType(DataType.Password)]
    [StringLength(100)]
    public string Contrasena { get; set; } = string.Empty;
}
