using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.Matriculas;

/// <summary>
/// Datos recibidos para actualizar una matrícula.
/// El identificador se recibe en la ruta del endpoint.
/// </summary>
public sealed class MatriculaActualizarDto
{
    [Range(1, int.MaxValue)]
    public int IdEstudiante { get; set; }

    /// <summary>Si se omite, se conserva la fecha actual del registro.</summary>
    public DateOnly? FechaMatricula { get; set; }

    [Required]
    [StringLength(20)]
    [RegularExpression("^(Matriculado|Retirado|Finalizado)$",
        ErrorMessage = "El estado debe ser Matriculado, Retirado o Finalizado.")]
    public string Estado { get; set; } = string.Empty;
}