using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.Cursos;

/// <summary>
/// Datos recibidos para crear un curso.
/// </summary>
public sealed class CursoCrearDto
{
    [Required]
    [StringLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Descripcion { get; set; }

    [Range(1, int.MaxValue)]
    public int Creditos { get; set; }
}