using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.UniversidadProfesores;

/// <summary>
/// Datos recibidos para asociar un profesor con una universidad.
/// </summary>
public sealed class UniversidadProfesorCrearDto
{
    [Range(1, int.MaxValue)]
    public int IdUniversidad { get; set; }

    [Range(1, int.MaxValue)]
    public int IdProfesor { get; set; }
}