using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.Universidades;

/// <summary>
/// Datos recibidos para crear una universidad.
/// </summary>
public sealed class UniversidadCrearDto
{
    [Required]
    [StringLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Correo { get; set; } = string.Empty;

    /// <summary>Si se omite, el procedimiento aplica el estado predeterminado.</summary>
    [StringLength(20)]
    public string? Estado { get; set; }

    [StringLength(20)]
    public string? Telefono { get; set; }
}
