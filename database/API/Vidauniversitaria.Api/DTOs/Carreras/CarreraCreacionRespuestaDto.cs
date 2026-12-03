using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.Carreras;

/// <summary>
/// Representa el identificador que devuelve el procedimiento al crear una carrera.
/// </summary>
public sealed class CarreraCreacionRespuestaDto
{
    [Column("idCarrera")]
    public int IdCarrera { get; set; }
}