using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.Suscripciones;

/// <summary>
/// Datos recibidos para actualizar una suscripción.
/// El identificador se recibe en la ruta del endpoint.
/// </summary>
public sealed class SuscripcionActualizarDto
{
    [Range(1, int.MaxValue)]
    public int IdUniversidad { get; set; }

    [Range(1, int.MaxValue)]
    public int IdPlan { get; set; }

    [Required]
    [StringLength(20)]
    [RegularExpression("^(Activa|Inactiva|Vencida)$",
        ErrorMessage = "El estado debe ser Activa, Inactiva o Vencida.")]
    public string Estado { get; set; } = string.Empty;

    [Required]
    public DateOnly? FechaInicio { get; set; }

    public DateOnly? FechaFin { get; set; }
}