using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.Evaluaciones;

/// <summary>
/// Datos recibidos para actualizar una evaluación.
/// El identificador se recibe en la ruta del endpoint.
/// </summary>
public sealed class EvaluacionActualizarDto
{
    [Range(1, int.MaxValue)]
    public int IdResennia { get; set; }

    /// <summary>Calificación entre 1 y 5.</summary>
    [Range(typeof(decimal), "1", "5")]
    public decimal Calificacion { get; set; }

    [StringLength(500)]
    public string? Comentario { get; set; }
}