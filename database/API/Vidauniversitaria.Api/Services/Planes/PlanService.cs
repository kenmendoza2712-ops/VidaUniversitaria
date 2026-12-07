using Microsoft.EntityFrameworkCore;
using Vidauniversitaria.Api.Data.Scaffold;
using Vidauniversitaria.Api.DTOs.Planes;

namespace Vidauniversitaria.Api.Services.Planes;

/// <summary>
/// Gestiona planes ejecutando sus procedimientos almacenados.
/// </summary>
public sealed class PlanService : IPlanService
{
    private readonly VidaUniversitariaScaffoldContext _context;

    public PlanService(VidaUniversitariaScaffoldContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtiene todos los planes.
    /// </summary>
    public async Task<List<PlanRespuestaDto>> ConsultarAsync(
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<PlanRespuestaDto>(
                $"EXEC VidaU.sp_Plan_Consultar")
            .ToListAsync(cancellationToken);
        return resultados;
    }

    /// <summary>
    /// Obtiene un plan por su identificador.
    /// </summary>
    public async Task<PlanRespuestaDto> ConsultarPorIdAsync(
        int idPlan,
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<PlanRespuestaDto>(
                $"EXEC VidaU.sp_Plan_ConsultarPorId @idPlan = {idPlan}")
            .ToListAsync(cancellationToken);

        return resultados.Single();
    }

    /// <summary>
    /// Crea un plan y devuelve el identificador generado.
    /// </summary>
    public async Task<int> CrearAsync(
        PlanCrearDto plan,
        CancellationToken cancellationToken)
    {
        var resultados = await _context.Database
            .SqlQuery<PlanCreacionRespuestaDto>(
                $"EXEC VidaU.sp_Plan_Agregar @Nombre = {plan.Nombre}, @Descripcion = {plan.Descripcion}, @Monto = {plan.Monto}")
            .ToListAsync(cancellationToken);

        var resultado = resultados.Single();
        return resultado.IdPlan;
    }

    /// <summary>
    /// Actualiza un plan existente.
    /// </summary>
    public async Task ActualizarAsync(
        int idPlan,
        PlanActualizarDto plan,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Plan_Actualizar @idPlan = {idPlan}, @Nombre = {plan.Nombre}, @Descripcion = {plan.Descripcion}, @Monto = {plan.Monto}",
            cancellationToken);
    }

    /// <summary>
    /// Elimina un plan por su identificador.
    /// </summary>
    public async Task EliminarAsync(
        int idPlan,
        CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"EXEC VidaU.sp_Plan_Eliminar @idPlan = {idPlan}",
            cancellationToken);
    }
}