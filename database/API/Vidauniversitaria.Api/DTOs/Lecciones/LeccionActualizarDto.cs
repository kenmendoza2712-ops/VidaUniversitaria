using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.Lecciones;

/// <summary>
/// Datos recibidos para actualizar una lección.
/// El identificador se recibe en la ruta del endpoint.
/// </summary>
public sealed class LeccionActualizarDto
{
    [Range(1, int.MaxValue)]
    public int IdCurso { get; set; }

    [Range(1, int.MaxValue)]
    public int IdProfesor { get; set; }

    [Required]
    [StringLength(100)]
    public string Horario { get; set; } = string.Empty;

    [StringLength(50)]
    public string? Aula { get; set; }

    [Range(1, int.MaxValue)]
    public int Cupo { get; set; }
}