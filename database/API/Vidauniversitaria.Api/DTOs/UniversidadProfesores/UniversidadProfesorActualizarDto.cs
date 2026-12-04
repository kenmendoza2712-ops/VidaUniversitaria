using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.UniversidadProfesores;

/// <summary>
/// Nuevos valores de la relación universidad-profesor.
/// Los valores actuales se reciben en la ruta del endpoint.
/// </summary>
public sealed class UniversidadProfesorActualizarDto
{
    [Range(1, int.MaxValue)]
    public int IdUniversidad { get; set; }

    [Range(1, int.MaxValue)]
    public int IdProfesor { get; set; }
}