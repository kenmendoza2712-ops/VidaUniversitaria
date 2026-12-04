using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.Matriculas;

/// <summary>
/// Representa un registro de matrícula devuelto por SQL Server.
/// </summary>
public sealed class MatriculaRespuestaDto
{
    [Column("idMatricula")]
    public int IdMatricula { get; set; }

    [Column("idEstudiante")]
    public int IdEstudiante { get; set; }

    public DateOnly FechaMatricula { get; set; }
    public string Estado { get; set; } = string.Empty;
}