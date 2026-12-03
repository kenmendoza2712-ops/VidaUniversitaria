using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.Cursos;

/// <summary>
/// Representa el identificador que devuelve el procedimiento al crear un curso.
/// </summary>
public sealed class CursoCreacionRespuestaDto
{
    [Column("idCurso")]
    public int IdCurso { get; set; }
}