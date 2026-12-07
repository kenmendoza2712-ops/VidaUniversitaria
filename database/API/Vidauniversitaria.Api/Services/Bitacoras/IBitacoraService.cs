using Vidauniversitaria.Api.DTOs.Bitacoras;

namespace Vidauniversitaria.Api.Services.Bitacoras;

/// <summary>
/// Define las operaciones de consulta y mantenimiento de la bitácora.
/// </summary>
public interface IBitacoraService
{
    Task<List<BitacoraRespuestaDto>> ConsultarAsync(CancellationToken cancellationToken);
    Task<BitacoraRespuestaDto> ConsultarPorIdAsync(int idBitacora, CancellationToken cancellationToken);
    Task<int> CrearAsync(BitacoraCrearDto bitacora, CancellationToken cancellationToken);
    Task ActualizarAsync(int idBitacora, BitacoraActualizarDto bitacora, CancellationToken cancellationToken);
    Task EliminarAsync(int idBitacora, CancellationToken cancellationToken);
}
