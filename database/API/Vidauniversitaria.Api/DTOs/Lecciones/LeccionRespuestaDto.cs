using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.Lecciones;

/// <summary>
/// Representa un registro de lección devuelto por SQL Server.
/// </summary>
public sealed class LeccionRespuestaDto
{
    [Column("idLeccion")]
    public int IdLeccion { get; set; }

    [Column("idCurso")]
    public int IdCurso { get; set; }

    [Column("idProfesor")]
    public int IdProfesor { get; set; }

    public string Horario { get; set; } = string.Empty;
    public string? Aula { get; set; }
    public int Cupo { get; set; }
}