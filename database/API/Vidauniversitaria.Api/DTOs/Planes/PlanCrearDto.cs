using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.Planes;

/// <summary>
/// Datos recibidos para crear un plan.
/// </summary>
public sealed class PlanCrearDto
{
    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Descripcion { get; set; }

    [Range(typeof(decimal), "0", "99999999.99",
        ParseLimitsInInvariantCulture = true,
        ConvertValueInInvariantCulture = true)]
    public decimal Monto { get; set; }
}
