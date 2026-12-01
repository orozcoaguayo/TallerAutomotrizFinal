using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.Application.Interfaces;

public interface IRecepcionService
{
    Task<PagedResult<RecepcionDto>> ListAsync(
        string? texto, string? estatus, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default);

    Task<RecepcionDto?> GetAsync(int idRecepcion, CancellationToken cancellationToken = default);

    /// <summary>
    /// Crea la recepción, opcionalmente desde una cita, y registra la lectura de kilometraje
    /// en la misma operación. Si viene de cita, marca la cita como atendida.
    /// </summary>
    Task<ServiceResult<RecepcionDto>> CreateAsync(
        RecepcionSaveRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<RecepcionDto>> UpdateAsync(
        int idRecepcion, RecepcionUpdateRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<RecepcionDto>> ChangeStatusAsync(
        int idRecepcion, string estatus, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EmpleadoCatalogoDto>> GetEmpleadosAsync(CancellationToken cancellationToken = default);
}
