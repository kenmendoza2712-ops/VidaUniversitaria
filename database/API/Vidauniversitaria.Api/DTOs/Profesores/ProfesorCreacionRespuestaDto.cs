using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.Profesores;

/// <summary>
/// Representa el identificador que devuelve el procedimiento al crear un profesor.
/// </summary>
public sealed class ProfesorCreacionRespuestaDto
{
    [Column("idProfesor")]
    public int IdProfesor { get; set; }
}