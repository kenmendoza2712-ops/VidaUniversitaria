using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.Lecciones;

/// <summary>
/// Id generado al crear una lección (SELECT @idNuevo AS idLeccion).
/// </summary>
public sealed class LeccionCreacionRespuestaDto
{
    [Column("idLeccion")]
    public int IdLeccion { get; set; }
}