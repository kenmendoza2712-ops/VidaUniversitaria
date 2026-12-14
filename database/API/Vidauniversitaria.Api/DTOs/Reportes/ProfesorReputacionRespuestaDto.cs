using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.Reportes;

public sealed class ProfesorReputacionRespuestaDto
{
    [Column("idProfesor")]
    public int IdProfesor { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public int TotalResennias { get; set; }
    public int TotalEvaluaciones { get; set; }
    public decimal? CalificacionPromedio { get; set; }
}
