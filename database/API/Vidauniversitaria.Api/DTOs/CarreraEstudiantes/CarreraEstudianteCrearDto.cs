using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.CarreraEstudiantes;

/// <summary>
/// Datos recibidos para inscribir un estudiante en una carrera.
/// </summary>
public sealed class CarreraEstudianteCrearDto
{
    [Range(1, int.MaxValue)]
    public int IdCarrera { get; set; }

    [Range(1, int.MaxValue)]
    public int IdEstudiante { get; set; }
}