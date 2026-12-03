using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.Planes;

/// <summary>
/// Representa el identificador que devuelve el procedimiento al crear un plan.
/// </summary>
public sealed class PlanCreacionRespuestaDto
{
    [Column("idPlan")]
    public int IdPlan { get; set; }
}