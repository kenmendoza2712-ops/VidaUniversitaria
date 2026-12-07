using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.Bitacoras;

/// <summary>
/// Representa una entrada de bitácora devuelta por SQL Server.
/// </summary>
public sealed class BitacoraRespuestaDto
{
    [Column("idBitacora")]
    public int IdBitacora { get; set; }

    [Column("idUsuario")]
    public int IdUsuario { get; set; }

    public string Accion { get; set; } = string.Empty;
    public string TablaAfectada { get; set; } = string.Empty;
    public DateTime FechaHora { get; set; }
    public string? Descripcion { get; set; }
}
