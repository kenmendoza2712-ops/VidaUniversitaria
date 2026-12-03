using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.Carreras;

/// <summary>
/// Datos recibidos para crear una carrera.
/// </summary>
public sealed class CarreraCrearDto
{
    [Required]
    [StringLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Descripcion { get; set; }
}