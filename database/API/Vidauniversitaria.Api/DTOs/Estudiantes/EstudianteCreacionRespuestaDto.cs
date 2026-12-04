using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.Estudiantes;

/// <summary>
/// Id generado al crear un estudiante (SELECT @idNuevo AS idEstudiante).
/// </summary>
public sealed class EstudianteCreacionRespuestaDto
{
    [Column("idEstudiante")]
    public int IdEstudiante { get; set; }
}