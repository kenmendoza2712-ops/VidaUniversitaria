using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.SedeCarreras;

/// <summary>
/// Representa una relación sede-carrera devuelta por SQL Server.
/// </summary>
public sealed class SedeCarreraRespuestaDto
{
    [Column("idSede")]
    public int IdSede { get; set; }

    [Column("idCarrera")]
    public int IdCarrera { get; set; }
}