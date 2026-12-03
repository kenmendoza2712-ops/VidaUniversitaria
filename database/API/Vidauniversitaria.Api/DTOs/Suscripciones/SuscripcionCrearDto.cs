using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.Suscripciones;

/// <summary>
/// Datos recibidos para crear una suscripción.
/// </summary>
public sealed class SuscripcionCrearDto
{
    [Range(1, int.MaxValue)]
    public int IdUniversidad { get; set; }

    [Range(1, int.MaxValue)]
    public int IdPlan { get; set; }

    /// <summary>Si se omite, el procedimiento establece Activa.</summary>
    [StringLength(20)]
    [RegularExpression("^(Activa|Inactiva|Vencida)$",
        ErrorMessage = "El estado debe ser Activa, Inactiva o Vencida.")]
    public string? Estado { get; set; }

    [Required]
    public DateOnly? FechaInicio { get; set; }

    public DateOnly? FechaFin { get; set; }
}