using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.Application.Interfaces;

public interface ICitaService
{
    Task<PagedResult<CitaDto>> ListAsync(
        string? texto, string? estatus, int? idAsesor, DateTime? desde, DateTime? hasta,
        int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<CitaDetalleDto?> GetAsync(int idCita, CancellationToken cancellationToken = default);

    /// <summary>Crea una cita y valida solapamiento del asesor, nunca de mecánicos.</summary>
    Task<ServiceResult<CitaDto>> CreateAsync(CitaSaveRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<CitaDto>> UpdateAsync(int idCita, CitaSaveRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<CitaDto>> ChangeStatusAsync(
        int idCita, CitaCambioEstatusRequest request, CancellationToken cancellationToken = default);

    Task<DisponibilidadAsesorDto> GetDisponibilidadAsync(
        int idAsesor, DateTime fechaHoraProgramada, short duracionEstimadaMin,
        int? idCitaExcluir = null, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ServicioCatalogoDto>> GetServiciosAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EmpleadoCatalogoDto>> GetAsesoresAsync(CancellationToken cancellationToken = default);
}
