using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.Evaluaciones;

/// <summary>
/// Representa un registro de evaluación devuelto por SQL Server.
/// </summary>
public sealed class EvaluacionRespuestaDto
{
    [Column("idEvaluacion")]
    public int IdEvaluacion { get; set; }

    [Column("idResennia")]
    public int IdResennia { get; set; }

    public decimal Calificacion { get; set; }
    public string? Comentario { get; set; }
}