using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.Application.Interfaces;

public interface IDiagnosticoService
{
    Task<PagedResult<DiagnosticoDto>> ListAsync(
        int? idOrdenTrabajo, string? estatus, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default);

    Task<DiagnosticoDetalleDto?> GetAsync(int idDiagnostico, CancellationToken cancellationToken = default);

    Task<ServiceResult<DiagnosticoDto>> CreateAsync(
        DiagnosticoSaveRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<DiagnosticoDto>> UpdateAsync(
        int idDiagnostico, DiagnosticoUpdateRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<DiagnosticoDto>> ChangeStatusAsync(
        int idDiagnostico, DiagnosticoEstatusRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<DiagnosticoFallaDto>> AddFallaAsync(
        int idDiagnostico, DiagnosticoFallaSaveRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> RemoveFallaAsync(
        int idDiagnostico, int idDiagnosticoFalla, CancellationToken cancellationToken = default);

    Task<ServiceResult<ResultadoPruebaDto>> AddResultadoAsync(
        int idDiagnostico, ResultadoPruebaSaveRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> RemoveResultadoAsync(
        int idDiagnostico, int idResultadoPrueba, CancellationToken cancellationToken = default);

    Task<ServiceResult<ObservacionDiagnosticoDto>> AddObservacionAsync(
        int idDiagnostico, ObservacionDiagnosticoSaveRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> RemoveObservacionAsync(
        int idDiagnostico, int idObservacion, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CatalogoFallaDto>> GetCatalogoFallasAsync(CancellationToken cancellationToken = default);
    Task<ServiceResult<CatalogoFallaDto>> CreateCatalogoFallaAsync(
        CatalogoFallaSaveRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PruebaDiagnosticoDto>> GetPruebasAsync(CancellationToken cancellationToken = default);
    Task<ServiceResult<PruebaDiagnosticoDto>> CreatePruebaAsync(
        PruebaDiagnosticoSaveRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UnidadMedidaDto>> GetUnidadesMedidaAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ImpuestoDto>> GetImpuestosAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ServicioCatalogoDto>> GetServiciosAsync(CancellationToken cancellationToken = default);
}
