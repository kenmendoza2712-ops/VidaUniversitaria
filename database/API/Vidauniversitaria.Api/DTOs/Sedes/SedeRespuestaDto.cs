using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.Sedes;

/// <summary>
/// Representa una sede devuelta por sus procedimientos almacenados.
/// </summary>
public sealed class SedeRespuestaDto
{
    [Column("idSede")]
    public int IdSede { get; set; }

    [Column("idUniversidad")]
    public int IdUniversidad { get; set; }

    public string Nombre { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string? Direccion { get; set; }
}