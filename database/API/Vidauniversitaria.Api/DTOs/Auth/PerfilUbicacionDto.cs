namespace Vidauniversitaria.Api.DTOs.Auth;

/// <summary>Vínculo académico devuelto por el segundo resultado del procedimiento de perfil.</summary>
public sealed class PerfilUbicacionDto
{
    public int IdUniversidad { get; set; }
    public string Universidad { get; set; } = string.Empty;
    public string EstadoUniversidad { get; set; } = string.Empty;
    public int IdSede { get; set; }
    public string Sede { get; set; } = string.Empty;
    public int IdCarrera { get; set; }
    public string Carrera { get; set; } = string.Empty;
    public bool SuscripcionVigente { get; set; }
}
