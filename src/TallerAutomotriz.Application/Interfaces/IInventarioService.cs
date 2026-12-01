using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.Application.Interfaces;

public interface IInventarioService
{
    Task<PagedResult<RefaccionDto>> ListRefaccionesAsync(
        string? texto, bool? activo, bool? soloStockBajo, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default);

    Task<RefaccionDto?> GetRefaccionAsync(int idRefaccion, CancellationToken cancellationToken = default);

    Task<ServiceResult<RefaccionDto>> CreateRefaccionAsync(
        RefaccionSaveRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<RefaccionDto>> UpdateRefaccionAsync(
        int idRefaccion, RefaccionSaveRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> SetRefaccionActivoAsync(
        int idRefaccion, bool activo, CancellationToken cancellationToken = default);

    Task<PagedResult<ExistenciaDto>> ListExistenciasAsync(
        string? texto, int? idAlmacen, bool? soloStockBajo, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default);

    Task<PagedResult<MovimientoInventarioDto>> ListMovimientosAsync(
        string? tipoMovimiento, int? idOrdenTrabajo, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<MovimientoInventarioDto>> CreateMovimientoAsync(
        MovimientoInventarioCreateRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CategoriaRefaccionDto>> GetCategoriasAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AlmacenDto>> GetAlmacenesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<UbicacionAlmacenDto>> GetUbicacionesAsync(int? idAlmacen, CancellationToken cancellationToken = default);
}
