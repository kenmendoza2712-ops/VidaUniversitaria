using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.CarreraEstudiantes;

/// <summary>
/// Nuevos valores de la relación carrera-estudiante.
/// Los valores actuales se reciben en la ruta del endpoint.
/// </summary>
public sealed class CarreraEstudianteActualizarDto
{
    [Range(1, int.MaxValue)]
    public int IdCarrera { get; set; }

    [Range(1, int.MaxValue)]
    public int IdEstudiante { get; set; }
}