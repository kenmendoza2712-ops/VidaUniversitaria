using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.Sedes;

/// <summary>
/// Datos recibidos para crear una sede.
/// </summary>
public sealed class SedeCrearDto
{
    [Range(1, int.MaxValue)]
    public int IdUniversidad { get; set; }

    [Required]
    [StringLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(20)]
    [RegularExpression("^(Activa|Inactiva)$",
        ErrorMessage = "El estado debe ser Activa o Inactiva.")]
    public string? Estado { get; set; }

    [StringLength(250)]
    public string? Direccion { get; set; }
}