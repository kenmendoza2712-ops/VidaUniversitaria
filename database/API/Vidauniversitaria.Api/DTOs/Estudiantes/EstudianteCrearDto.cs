using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.Estudiantes;

/// <summary>
/// Datos recibidos para crear un estudiante.
/// </summary>
public sealed class EstudianteCrearDto
{
    [Range(1, int.MaxValue)]
    public int IdUsuario { get; set; }

    [Required]
    [StringLength(20)]
    public string Carnet { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string Carrera { get; set; } = string.Empty;

    [Range(2000, 2100)]
    public int AnnoIngreso { get; set; }
}