using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.Auth;

/// <summary>
/// Perfil del usuario autenticado devuelto por VidaU.sp_Auth_ObtenerPerfil.
/// </summary>
public sealed class PerfilRespuestaDto
{
    [Column("idUsuario")]
    public int IdUsuario { get; set; }

    public string Nombre { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;

    [Column("idRol")]
    public int IdRol { get; set; }

    public string Rol { get; set; } = string.Empty;

    [Column("idEstudiante")]
    public int? IdEstudiante { get; set; }

    public string? Carnet { get; set; }
    public string? CarreraEstudiante { get; set; }
    public int? AnnoIngreso { get; set; }

    /// <summary>Universidades, sedes y carreras vinculadas al perfil estudiantil.</summary>
    public List<PerfilUbicacionDto> Ubicaciones { get; set; } = [];
}
