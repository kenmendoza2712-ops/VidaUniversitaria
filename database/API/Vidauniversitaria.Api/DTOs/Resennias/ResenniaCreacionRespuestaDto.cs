using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.Resennias;

/// <summary>
/// Id generado al crear una reseña (SELECT @idNuevo AS idResennia).
/// </summary>
public sealed class ResenniaCreacionRespuestaDto
{
    [Column("idResennia")]
    public int IdResennia { get; set; }
}