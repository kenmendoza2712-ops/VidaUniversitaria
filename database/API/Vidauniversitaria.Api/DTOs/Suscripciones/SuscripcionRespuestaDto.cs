using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.Suscripciones;

/// <summary>
/// Representa una suscripción devuelta por sus procedimientos almacenados.
/// </summary>
public sealed class SuscripcionRespuestaDto
{
    [Column("idSuscripcion")]
    public int IdSuscripcion { get; set; }

    [Column("idUniversidad")]
    public int IdUniversidad { get; set; }

    [Column("idPlan")]
    public int IdPlan { get; set; }

    public string Estado { get; set; } = string.Empty;
    public DateOnly FechaInicio { get; set; }
    public DateOnly? FechaFin { get; set; }
}