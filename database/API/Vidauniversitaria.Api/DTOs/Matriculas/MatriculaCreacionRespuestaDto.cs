using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.Matriculas;

/// <summary>
/// Id generado al crear una matrícula (SELECT @idNuevo AS idMatricula).
/// </summary>
public sealed class MatriculaCreacionRespuestaDto
{
    [Column("idMatricula")]
    public int IdMatricula { get; set; }
}