using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.Estudiantes;

/// <summary>
/// Representa un registro de estudiante devuelto por SQL Server.
/// </summary>
public sealed class EstudianteRespuestaDto
{
    [Column("idEstudiante")]
    public int IdEstudiante { get; set; }

    [Column("idUsuario")]
    public int IdUsuario { get; set; }

    public string Carnet { get; set; } = string.Empty;
    public string Carrera { get; set; } = string.Empty;
    public int AnnoIngreso { get; set; }
}