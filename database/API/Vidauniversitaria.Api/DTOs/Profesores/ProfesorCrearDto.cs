using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.Profesores;

/// <summary>
/// Datos recibidos para crear un profesor.
/// </summary>
public sealed class ProfesorCrearDto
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