using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.Application.Interfaces;

public interface IFinanzasService
{
    Task<IReadOnlyList<CajaDto>> ListCajasAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MetodoPagoDto>> ListMetodosPagoAsync(CancellationToken cancellationToken = default);
    Task<PagedResult<TurnoCajaDto>> ListTurnosCajaAsync(string? estatus, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<ServiceResult<TurnoCajaDto>> OpenTurnoCajaAsync(TurnoCajaOpenRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<TurnoCajaDto>> CloseTurnoCajaAsync(int idTurnoCaja, TurnoCajaCloseRequest request, CancellationToken cancellationToken = default);
    Task<PagedResult<MovimientoCajaDto>> ListMovimientosCajaAsync(int? idTurnoCaja, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<ServiceResult<MovimientoCajaDto>> CreateMovimientoCajaAsync(MovimientoCajaCreateRequest request, CancellationToken cancellationToken = default);

    Task<PagedResult<PagoDto>> ListPagosAsync(string? texto, int? idOrdenTrabajo, string? estatus, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<PagoDto?> GetPagoAsync(int idPago, CancellationToken cancellationToken = default);
    Task<ServiceResult<PagoDto>> CreatePagoAsync(PagoCreateRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<PagoDto>> CancelPagoAsync(int idPago, CancellationToken cancellationToken = default);

    Task<PagedResult<FacturaDto>> ListFacturasAsync(string? texto, int? idOrdenTrabajo, string? estatus, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<FacturaDto?> GetFacturaAsync(int idFactura, CancellationToken cancellationToken = default);
    Task<ServiceResult<FacturaDto>> CreateFacturaAsync(FacturaCreateRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<FacturaDto>> ChangeFacturaEstatusAsync(int idFactura, string estatus, CancellationToken cancellationToken = default);
}
