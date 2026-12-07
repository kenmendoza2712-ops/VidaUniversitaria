using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.Roles;

/// <summary>
/// Datos recibidos para actualizar un rol existente.
/// </summary>
public sealed class RolActualizarDto
{
    [Required]
    [StringLength(50)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Descripcion { get; set; }
}
