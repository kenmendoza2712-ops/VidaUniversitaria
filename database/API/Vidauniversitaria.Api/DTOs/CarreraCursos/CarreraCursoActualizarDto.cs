using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.CarreraCursos;

/// <summary>
/// Nuevos valores de la relación carrera-curso.
/// Los valores actuales se reciben en la ruta del endpoint.
/// </summary>
public sealed class CarreraCursoActualizarDto
{
    [Range(1, int.MaxValue)]
    public int IdCarrera { get; set; }

    [Range(1, int.MaxValue)]
    public int IdCurso { get; set; }
}