using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.CarreraCursos;

/// <summary>
/// Representa una relación carrera-curso devuelta por SQL Server.
/// </summary>
public sealed class CarreraCursoRespuestaDto
{
    [Column("idCarrera")]
    public int IdCarrera { get; set; }

    [Column("idCurso")]
    public int IdCurso { get; set; }
}