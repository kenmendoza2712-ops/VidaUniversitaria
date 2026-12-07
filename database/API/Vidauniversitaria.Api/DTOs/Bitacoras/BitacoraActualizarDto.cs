using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.Bitacoras;

/// <summary>
/// Datos para actualizar una entrada existente de la bitácora.
/// </summary>
public sealed class BitacoraActualizarDto
{
    [Range(1, int.MaxValue)]
    public int IdUsuario { get; set; }

    [Required]
    [StringLength(100)]
    public string Accion { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string TablaAfectada { get; set; } = string.Empty;

    public DateTime? FechaHora { get; set; }

    [StringLength(500)]
    public string? Descripcion { get; set; }
}
