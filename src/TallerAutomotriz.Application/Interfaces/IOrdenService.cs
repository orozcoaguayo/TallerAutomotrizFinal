using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.Application.Interfaces;

public interface IOrdenService
{
    Task<PagedResult<OrdenTrabajoDto>> ListAsync(
        string? texto, int? idEstadoOrden, string? prioridad,
        int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<OrdenDetalleDto?> GetAsync(int idOrdenTrabajo, CancellationToken cancellationToken = default);

    /// <summary>Abre una orden a partir de una recepción (relación 1:1) y deja el primer historial de estado.</summary>
    Task<ServiceResult<OrdenTrabajoDto>> CreateFromRecepcionAsync(
        OrdenCreacionRequest request, CancellationToken cancellationToken = default);

    /// <summary>Cambia el estado y escribe historial en la misma operación.</summary>
    Task<ServiceResult<OrdenTrabajoDto>> ChangeStatusAsync(
        int idOrdenTrabajo, OrdenCambioEstadoRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<OrdenTrabajoDto>> UpdateAsync(
        int idOrdenTrabajo, OrdenUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asigna empleado. Para roles de técnico valida disponibilidad: sin otra asignación activa vigente.
    /// </summary>
    Task<ServiceResult<AsignacionOrdenDto>> AssignAsync(
        int idOrdenTrabajo, AsignacionOrdenSaveRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<AsignacionOrdenDto>> ReleaseAsync(
        int idOrdenTrabajo, int idAsignacionOrden, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HistorialEstadoOrdenDto>> GetHistorialAsync(
        int idOrdenTrabajo, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AsignacionOrdenDto>> GetAsignacionesAsync(
        int idOrdenTrabajo, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EstadoOrdenDto>> GetEstadosAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EmpleadoCatalogoDto>> GetEmpleadosAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<UsuarioRegistroDto>> GetUsuariosAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RecepcionDto>> GetRecepcionesSinOrdenAsync(CancellationToken cancellationToken = default);
}
