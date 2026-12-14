using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.Auth;

/// <summary>
/// Datos del registro público. No incluye el rol: el procedimiento asigna siempre Estudiante.
/// Si se envía alguno de Carnet, IdCarrera o AnnoIngreso, deben enviarse los tres.
/// </summary>
public sealed class RegistroDto : IValidatableObject
{
    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Apellidos { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Correo { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 8)]
    public string Contrasena { get; set; } = string.Empty;

    [StringLength(20)]
    public string? Carnet { get; set; }

    [Range(1, int.MaxValue)]
    public int? IdCarrera { get; set; }

    [Range(2000, 2100)]
    public int? AnnoIngreso { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var algunoEnviado = !string.IsNullOrWhiteSpace(Carnet) || IdCarrera is not null || AnnoIngreso is not null;
        var todosEnviados = !string.IsNullOrWhiteSpace(Carnet) && IdCarrera is not null && AnnoIngreso is not null;

        if (algunoEnviado && !todosEnviados)
        {
            yield return new ValidationResult(
                "Para crear el perfil de estudiante se requieren carnet, carrera y año de ingreso.",
                [nameof(Carnet), nameof(IdCarrera), nameof(AnnoIngreso)]);
        }
    }
}
