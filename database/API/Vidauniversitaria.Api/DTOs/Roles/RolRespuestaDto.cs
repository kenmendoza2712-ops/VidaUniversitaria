using System.ComponentModel.DataAnnotations.Schema;

namespace Vidauniversitaria.Api.DTOs.Roles;

/// <summary>
/// Representa un rol devuelto por SQL Server.
/// </summary>
public sealed class RolRespuestaDto
{
    [Column("idRol")]
    public int IdRol { get; set; }

    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
}
