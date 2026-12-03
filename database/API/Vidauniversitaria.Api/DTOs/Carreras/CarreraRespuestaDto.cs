using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.Carreras;

/// <summary>
/// Representa una carrera devuelta por sus procedimientos almacenados.
/// </summary>
public sealed class CarreraRespuestaDto
{
    [Column("idCarrera")]
    public int IdCarrera { get; set; }

    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
}