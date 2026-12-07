using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.Roles;

/// <summary>
/// Datos recibidos para crear un rol.
/// </summary>
public sealed class RolCrearDto
{
    [Required]
    [StringLength(50)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Descripcion { get; set; }
}
