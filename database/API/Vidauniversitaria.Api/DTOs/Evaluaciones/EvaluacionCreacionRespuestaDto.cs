using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.Evaluaciones;

/// <summary>
/// Id generado al crear una evaluación (SELECT @idNuevo AS idEvaluacion).
/// </summary>
public sealed class EvaluacionCreacionRespuestaDto
{
    [Column("idEvaluacion")]
    public int IdEvaluacion { get; set; }
}