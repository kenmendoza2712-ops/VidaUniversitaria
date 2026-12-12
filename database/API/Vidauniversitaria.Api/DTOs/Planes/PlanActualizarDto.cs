using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.Planes;

/// <summary>
/// Datos recibidos para actualizar un plan.
/// El identificador se recibe en la ruta del endpoint.
/// </summary>
public sealed class PlanActualizarDto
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
