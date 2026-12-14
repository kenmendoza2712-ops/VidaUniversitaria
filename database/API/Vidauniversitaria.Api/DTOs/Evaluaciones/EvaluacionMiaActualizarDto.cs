using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.Evaluaciones;

/// <summary>Calificación y comentario que el estudiante puede cambiar en su evaluación.</summary>
public sealed class EvaluacionMiaActualizarDto
{
    [Range(typeof(decimal), "1", "5")]
    public decimal Calificacion { get; set; }

    [StringLength(500)]
    public string? Comentario { get; set; }
}
