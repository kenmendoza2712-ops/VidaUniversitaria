using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.Carreras;

/// <summary>
/// Datos recibidos para actualizar una carrera.
/// El identificador se recibe en la ruta del endpoint.
/// </summary>
public sealed class CarreraActualizarDto
{
    [Required]
    [StringLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Descripcion { get; set; }
}