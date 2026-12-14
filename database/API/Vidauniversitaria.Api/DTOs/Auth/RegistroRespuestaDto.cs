using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.Auth;

/// <summary>
/// Identificadores generados por VidaU.sp_Auth_RegistrarUsuario.
/// IdEstudiante es nulo cuando no se creó el perfil de estudiante.
/// </summary>
public sealed class RegistroRespuestaDto
{
    [Column("idUsuario")]
    public int IdUsuario { get; set; }

    [Column("idEstudiante")]
    public int? IdEstudiante { get; set; }
}
