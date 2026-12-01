using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.Application.Interfaces;

public interface IReportesNotificacionesService
{
    Task<IReadOnlyList<ReporteOrdenItemDto>> GetReporteOrdenesAsync(DateTime? desde, DateTime? hasta, int? idEstadoOrden, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ReporteIngresoItemDto>> GetReporteIngresosAsync(DateTime? desde, DateTime? hasta, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ReporteInventarioItemDto>> GetReporteInventarioAsync(bool? soloStockBajo, CancellationToken cancellationToken = default);
    Task<HistorialServicioVehiculoDto?> GetHistorialServicioVehiculoAsync(int idVehiculo, CancellationToken cancellationToken = default);
    string BuildCsv<T>(IEnumerable<T> rows, (string Header, Func<T, object?> Getter)[] columns);

    Task<PagedResult<RecordatorioDto>> ListRecordatoriosAsync(string? estatus, string? canal, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<ServiceResult<RecordatorioDto>> CreateRecordatorioAsync(RecordatorioCreateRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<RecordatorioDto>> ChangeRecordatorioEstatusAsync(int idRecordatorio, string estatus, CancellationToken cancellationToken = default);

    Task<PagedResult<SeguimientoDto>> ListSeguimientosAsync(string? estatus, string? tipo, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<ServiceResult<SeguimientoDto>> CreateSeguimientoAsync(SeguimientoCreateRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<SeguimientoDto>> ChangeSeguimientoEstatusAsync(int idSeguimiento, SeguimientoEstatusRequest request, CancellationToken cancellationToken = default);
}
