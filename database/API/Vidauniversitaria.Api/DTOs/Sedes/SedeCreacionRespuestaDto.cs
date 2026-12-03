using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.Sedes;

/// <summary>
/// Representa el identificador que devuelve el procedimiento al crear una sede.
/// </summary>
public sealed class SedeCreacionRespuestaDto
{
    [Column("idSede")]
    public int IdSede { get; set; }
}