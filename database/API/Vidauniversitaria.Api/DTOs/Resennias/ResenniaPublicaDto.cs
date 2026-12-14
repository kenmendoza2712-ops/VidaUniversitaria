using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.Resennias;

/// <summary>Datos que se pueden mostrar públicamente de una reseña visible.</summary>
public sealed class ResenniaPublicaDto
{
    [Column("idResennia")]
    public int IdResennia { get; set; }

    [Column("idLeccion")]
    public int IdLeccion { get; set; }

    public string Estado { get; set; } = string.Empty;
    public bool EsAnonima { get; set; }
    public string NombreCurso { get; set; } = string.Empty;
    public string NombreProfesor { get; set; } = string.Empty;
    public DateTime FechaResennia { get; set; }
}
