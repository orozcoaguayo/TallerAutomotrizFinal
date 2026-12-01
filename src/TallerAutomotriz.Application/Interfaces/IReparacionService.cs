using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.Application.Interfaces;

public interface IReparacionService
{
    Task<PagedResult<OrdenServicioDto>> ListOrdenServiciosAsync(
        string? texto, int? idOrdenTrabajo, string? estatus, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default);

    Task<OrdenServicioDetalleDto?> GetOrdenServicioAsync(int idOrdenServicio, CancellationToken cancellationToken = default);

    Task<ServiceResult<OrdenServicioDto>> CreateOrdenServicioAsync(
        OrdenServicioCreateRequest request, int idUsuario, CancellationToken cancellationToken = default);

    Task<ServiceResult<OrdenServicioDto>> ChangeOrdenServicioStatusAsync(
        int idOrdenServicio, ReparacionEstatusRequest request, int idUsuario, CancellationToken cancellationToken = default);

    Task<ServiceResult<OperacionReparacionDto>> AddOperacionAsync(
        int idOrdenServicio, OperacionReparacionCreateRequest request, int idUsuario, CancellationToken cancellationToken = default);

    Task<ServiceResult<OperacionReparacionDto>> ChangeOperacionStatusAsync(
        int idOperacion, ReparacionEstatusRequest request, int idUsuario, CancellationToken cancellationToken = default);

    Task<ServiceResult<TareaReparacionDto>> AddTareaAsync(
        int idOperacion, TareaReparacionCreateRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<TareaReparacionDto>> ChangeTareaStatusAsync(
        int idTarea, ReparacionEstatusRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<TareaEmpleadoDto>> AssignEmpleadoToTareaAsync(
        int idTarea, TareaEmpleadoCreateRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<int>> AddTiempoTrabajoAsync(
        int idTareaEmpleado, TiempoTrabajoCreateRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PruebaCalidadDto>> ListPruebasCalidadAsync(
        int idOrdenTrabajo, CancellationToken cancellationToken = default);

    Task<ServiceResult<PruebaCalidadDto>> AddPruebaCalidadAsync(
        int idOrdenTrabajo, PruebaCalidadCreateRequest request, CancellationToken cancellationToken = default);
}
