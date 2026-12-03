using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.Sedes;

/// <summary>
/// Datos recibidos para actualizar una sede.
/// El identificador de la sede se recibe en la ruta.
/// </summary>
public sealed class SedeActualizarDto
{
    [Range(1, int.MaxValue)]
    public int IdUniversidad { get; set; }

    [Required]
    [StringLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    [RegularExpression("^(Activa|Inactiva)$",
        ErrorMessage = "El estado debe ser Activa o Inactiva.")]
    public string Estado { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Direccion { get; set; }
}