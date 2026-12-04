using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.Matriculas;

/// <summary>
/// Datos recibidos para crear una matrícula.
/// </summary>
public sealed class MatriculaCrearDto
{
    [Range(1, int.MaxValue)]
    public int IdEstudiante { get; set; }

    /// <summary>Si se omite, el procedimiento usa la fecha actual.</summary>
    public DateOnly? FechaMatricula { get; set; }

    /// <summary>Si se omite, el procedimiento establece Matriculado.</summary>
    [StringLength(20)]
    [RegularExpression("^(Matriculado|Retirado|Finalizado)$",
        ErrorMessage = "El estado debe ser Matriculado, Retirado o Finalizado.")]
    public string? Estado { get; set; }
}