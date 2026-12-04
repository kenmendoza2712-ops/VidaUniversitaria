using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.CarreraCursos;

/// <summary>
/// Datos recibidos para asociar un curso con una carrera.
/// </summary>
public sealed class CarreraCursoCrearDto
{
    [Range(1, int.MaxValue)]
    public int IdCarrera { get; set; }

    [Range(1, int.MaxValue)]
    public int IdCurso { get; set; }
}