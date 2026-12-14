using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.Auth;

/// <summary>
/// Nuevo rol de un usuario. Solo lo puede enviar un administrador.
/// </summary>
public sealed class CambiarRolDto
{
    [Range(1, int.MaxValue)]
    public int IdRol { get; set; }
}
