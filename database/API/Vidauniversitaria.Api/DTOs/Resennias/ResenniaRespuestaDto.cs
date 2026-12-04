using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.Resennias;

/// <summary>
/// Representa un registro de reseña devuelto por SQL Server.
/// </summary>
public sealed class ResenniaRespuestaDto
{
    [Column("idResennia")]
    public int IdResennia { get; set; }

    [Column("idLeccion")]
    public int IdLeccion { get; set; }

    [Column("idEstudiante")]
    public int IdEstudiante { get; set; }

    public string Estado { get; set; } = string.Empty;
    public bool EsAnonima { get; set; }
    public string NombreCurso { get; set; } = string.Empty;
    public string NombreProfesor { get; set; } = string.Empty;
    public DateTime FechaResennia { get; set; }
}