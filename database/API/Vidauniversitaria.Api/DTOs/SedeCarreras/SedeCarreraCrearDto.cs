using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.SedeCarreras;

/// <summary>
/// Datos recibidos para asociar una carrera con una sede.
/// </summary>
public sealed class SedeCarreraCrearDto
{
    [Range(1, int.MaxValue)]
    public int IdSede { get; set; }

    [Range(1, int.MaxValue)]
    public int IdCarrera { get; set; }
}