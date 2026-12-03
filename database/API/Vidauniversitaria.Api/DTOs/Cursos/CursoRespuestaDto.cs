using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.Cursos;

/// <summary>
/// Representa un curso devuelto por los procedimientos almacenados.
/// </summary>
public sealed class CursoRespuestaDto
{
    [Column("idCurso")]
    public int IdCurso { get; set; }

    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public int Creditos { get; set; }
}