using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.Planes;

/// <summary>
/// Representa un plan devuelto por los procedimientos almacenados de Plan.
/// </summary>
public sealed class PlanRespuestaDto
{
    [Column("idPlan")]
    public int IdPlan { get; set; }

    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public decimal Monto { get; set; }
}