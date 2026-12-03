using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.Profesores;

/// <summary>
/// Datos recibidos para actualizar un profesor.
/// El identificador se recibe en la ruta del endpoint.
/// </summary>
public sealed class ProfesorActualizarDto
{
    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Apellido { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Correo { get; set; } = string.Empty;
}