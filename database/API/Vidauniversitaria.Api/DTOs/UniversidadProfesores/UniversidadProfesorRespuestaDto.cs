using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.UniversidadProfesores;

/// <summary>
/// Representa una relación universidad-profesor devuelta por SQL Server.
/// </summary>
public sealed class UniversidadProfesorRespuestaDto
{
    [Column("idUniversidad")]
    public int IdUniversidad { get; set; }

    [Column("idProfesor")]
    public int IdProfesor { get; set; }
}