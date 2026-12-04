using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.SedeCarreras;

/// <summary>
/// Nuevos valores de la relación sede-carrera.
/// Los valores actuales se reciben en la ruta del endpoint.
/// </summary>
public sealed class SedeCarreraActualizarDto
{
    [Range(1, int.MaxValue)]
    public int IdSede { get; set; }

    [Range(1, int.MaxValue)]
    public int IdCarrera { get; set; }
}