using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.Cursos;

/// <summary>
/// Datos recibidos para actualizar un curso.
/// El identificador se recibe en la ruta del endpoint.
/// </summary>
public sealed class CursoActualizarDto
{
    [Required]
    [StringLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Descripcion { get; set; }

    [Range(1, int.MaxValue)]
    public int Creditos { get; set; }
}