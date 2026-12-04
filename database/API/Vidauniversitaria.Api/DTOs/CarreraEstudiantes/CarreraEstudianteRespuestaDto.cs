using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.CarreraEstudiantes;

/// <summary>
/// Representa una relación carrera-estudiante devuelta por SQL Server.
/// </summary>
public sealed class CarreraEstudianteRespuestaDto
{
    [Column("idCarrera")]
    public int IdCarrera { get; set; }

    [Column("idEstudiante")]
    public int IdEstudiante { get; set; }
}