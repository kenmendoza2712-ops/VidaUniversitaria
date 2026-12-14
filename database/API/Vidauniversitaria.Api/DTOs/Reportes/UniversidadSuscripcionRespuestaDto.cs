using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.Reportes;

public sealed class UniversidadSuscripcionRespuestaDto
{
    [Column("idUniversidad")]
    public int IdUniversidad { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public bool SuscripcionVigente { get; set; }
}
