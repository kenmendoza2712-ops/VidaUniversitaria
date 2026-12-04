using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.Resennias;

/// <summary>
/// Datos recibidos para actualizar una reseña.
/// El identificador se recibe en la ruta del endpoint.
/// </summary>
public sealed class ResenniaActualizarDto
{
    [Range(1, int.MaxValue)]
    public int IdLeccion { get; set; }

    [Range(1, int.MaxValue)]
    public int IdEstudiante { get; set; }

    [Required]
    [StringLength(20)]
    [RegularExpression("^(Visible|Oculta|EnRevision)$",
        ErrorMessage = "El estado debe ser Visible, Oculta o EnRevision.")]
    public string Estado { get; set; } = string.Empty;

    public bool EsAnonima { get; set; }

    /// <summary>Si se omite, se conserva la fecha actual del registro.</summary>
    public DateTime? FechaResennia { get; set; }
}