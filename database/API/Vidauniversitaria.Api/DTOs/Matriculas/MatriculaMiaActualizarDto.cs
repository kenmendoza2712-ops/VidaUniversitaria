using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.Matriculas;

/// <summary>Campos que un estudiante puede modificar de su propia matrícula.</summary>
public sealed class MatriculaMiaActualizarDto
{
    [Required]
    [StringLength(20)]
    [RegularExpression("^(Matriculado|Retirado)$",
        ErrorMessage = "El estado debe ser Matriculado o Retirado.")]
    public string Estado { get; set; } = string.Empty;
}
