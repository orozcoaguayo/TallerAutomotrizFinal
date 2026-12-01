using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.Application.Interfaces;

public interface IGarantiaService
{
    Task<PagedResult<GarantiaDto>> ListAsync(string? texto, string? estatus, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<GarantiaDto?> GetAsync(int idGarantia, CancellationToken cancellationToken = default);
    Task<ServiceResult<GarantiaDto>> CreateAsync(GarantiaCreateRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<GarantiaDto>> ChangeStatusAsync(int idGarantia, string estatus, CancellationToken cancellationToken = default);
    Task<ServiceResult<ReclamacionGarantiaDto>> AddReclamacionAsync(int idGarantia, ReclamacionCreateRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<ReclamacionGarantiaDto>> DictaminarReclamacionAsync(int idReclamacion, ReclamacionDictamenRequest request, CancellationToken cancellationToken = default);
}
