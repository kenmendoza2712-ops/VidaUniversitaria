using Vidauniversitaria.Api.DTOs.Reportes;

namespace Vidauniversitaria.Api.Services.Reportes;

public interface IReporteService
{
    Task<List<UniversidadSuscripcionRespuestaDto>> ConsultarSuscripcionesAsync(
        int? idUniversidad, CancellationToken cancellationToken);

    Task<List<ProfesorReputacionRespuestaDto>> ConsultarReputacionAsync(
        int? idProfesor, CancellationToken cancellationToken);
}
