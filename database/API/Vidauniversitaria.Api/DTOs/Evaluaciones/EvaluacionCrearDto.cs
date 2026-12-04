using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.Evaluaciones;

/// <summary>
/// Datos recibidos para crear una evaluación.
/// </summary>
public sealed class EvaluacionCrearDto
{
    [Range(1, int.MaxValue)]
    public int IdResennia { get; set; }

    /// <summary>Calificación entre 1 y 5.</summary>
    [Range(typeof(decimal), "1", "5")]
    public decimal Calificacion { get; set; }

    [StringLength(500)]
    public string? Comentario { get; set; }
}