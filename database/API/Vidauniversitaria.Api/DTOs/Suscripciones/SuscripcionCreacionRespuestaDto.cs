using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.Suscripciones;

/// <summary>
/// Representa el identificador que devuelve el procedimiento al crear una suscripción.
/// </summary>
public sealed class SuscripcionCreacionRespuestaDto
{
    [Column("idSuscripcion")]
    public int IdSuscripcion { get; set; }
}