using Microsoft.EntityFrameworkCore;
using Vidauniversitaria.Api.Data.Scaffold;
using Vidauniversitaria.Api.DTOs.Reportes;

namespace Vidauniversitaria.Api.Services.Reportes;

public sealed class ReporteService(VidaUniversitariaScaffoldContext context) : IReporteService
{
    public Task<List<UniversidadSuscripcionRespuestaDto>> ConsultarSuscripcionesAsync(
        int? idUniversidad, CancellationToken cancellationToken) => context.Database
        .SqlQuery<UniversidadSuscripcionRespuestaDto>(
            $"EXEC VidaU.sp_Suscripcion_ConsultarVigencia @idUniversidad = {idUniversidad}")
        .ToListAsync(cancellationToken);

    public Task<List<ProfesorReputacionRespuestaDto>> ConsultarReputacionAsync(
        int? idProfesor, CancellationToken cancellationToken) => context.Database
        .SqlQuery<ProfesorReputacionRespuestaDto>(
            $"EXEC VidaU.sp_Profesor_ConsultarReputacion @idProfesor = {idProfesor}")
        .ToListAsync(cancellationToken);
}
