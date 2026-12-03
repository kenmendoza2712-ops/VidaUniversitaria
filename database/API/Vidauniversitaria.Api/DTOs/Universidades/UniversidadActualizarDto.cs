using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.Universidades;

/// <summary>
/// Datos recibidos para actualizar una universidad.
/// El identificador se recibe en la ruta del endpoint.
/// </summary>
public sealed class UniversidadActualizarDto
{
    [Required]
    [StringLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Correo { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string Estado { get; set; } = string.Empty;

    [StringLength(20)]
    public string? Telefono { get; set; }
}