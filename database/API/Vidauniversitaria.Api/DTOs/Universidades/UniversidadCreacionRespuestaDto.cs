using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.Universidades;

/// <summary>
/// Representa el identificador devuelto al crear una universidad.
/// </summary>
public sealed class UniversidadCreacionRespuestaDto
{
    [Column("idUniversidad")]
    public int IdUniversidad { get; set; }
}