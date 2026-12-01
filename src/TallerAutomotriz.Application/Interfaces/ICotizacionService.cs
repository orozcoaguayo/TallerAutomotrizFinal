using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.Application.Interfaces;

public interface ICotizacionService
{
    Task<PagedResult<CotizacionResumenDto>> ListAsync(
        int? idOrdenTrabajo, string? estatus, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default);

    Task<CotizacionDetalleDto?> GetAsync(int idCotizacion, CancellationToken cancellationToken = default);

    Task<ServiceResult<CotizacionResumenDto>> CreateAsync(
        CotizacionSaveRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<CotizacionResumenDto>> ChangeStatusAsync(
        int idCotizacion, CotizacionEstatusRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<VersionCotizacionDto>> AddVersionAsync(
        int idCotizacion, VersionCotizacionSaveRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<AutorizacionCotizacionDto>> AddAutorizacionAsync(
        int idCotizacion, int idVersion, AutorizacionCotizacionSaveRequest request,
        CancellationToken cancellationToken = default);
}
