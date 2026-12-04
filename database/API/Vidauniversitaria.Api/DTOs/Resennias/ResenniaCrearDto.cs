using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.Resennias;

/// <summary>
/// Datos recibidos para crear una reseña.
/// El curso y el profesor los copia el procedimiento desde la lección.
/// </summary>
public sealed class ResenniaCrearDto
{
    [Range(1, int.MaxValue)]
    public int IdLeccion { get; set; }

    [Range(1, int.MaxValue)]
    public int IdEstudiante { get; set; }

    /// <summary>Si se omite, el procedimiento establece EnRevision.</summary>
    [StringLength(20)]
    [RegularExpression("^(Visible|Oculta|EnRevision)$",
        ErrorMessage = "El estado debe ser Visible, Oculta o EnRevision.")]
    public string? Estado { get; set; }

    /// <summary>Si se omite, la reseña es anónima.</summary>
    public bool? EsAnonima { get; set; }

    /// <summary>Si se omite, el procedimiento usa la fecha y hora actuales.</summary>
    public DateTime? FechaResennia { get; set; }
}