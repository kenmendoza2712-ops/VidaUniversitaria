using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.Auth;

/// <summary>
/// Evento de autenticación devuelto por VidaU.sp_Auth_ConsultarHistorial.
/// </summary>
public sealed class HistorialRespuestaDto
{
    [Column("idBitacora")]
    public int IdBitacora { get; set; }

    public string Accion { get; set; } = string.Empty;
    public string TablaAfectada { get; set; } = string.Empty;
    public DateTime FechaHora { get; set; }
    public string? Descripcion { get; set; }
}
