using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.Profesores;

/// <summary>
/// Representa un profesor devuelto por sus procedimientos almacenados.
/// </summary>
public sealed class ProfesorRespuestaDto
{
    [Column("idProfesor")]
    public int IdProfesor { get; set; }

    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
}