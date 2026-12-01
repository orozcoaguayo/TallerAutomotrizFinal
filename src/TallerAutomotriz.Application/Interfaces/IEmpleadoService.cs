using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.Application.Interfaces;

public interface IEmpleadoService
{
    Task<PagedResult<EmpleadoDto>> ListAsync(
        string? texto, string? estatus, int? idPuesto, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default);

    Task<EmpleadoDetalleDto?> GetAsync(int idEmpleado, CancellationToken cancellationToken = default);

    Task<ServiceResult<EmpleadoDto>> CreateAsync(
        EmpleadoSaveRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<EmpleadoDto>> UpdateAsync(
        int idEmpleado, EmpleadoSaveRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<EmpleadoDto>> ChangeStatusAsync(
        int idEmpleado, EmpleadoEstatusRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<EmpleadoEspecialidadDto>> AddEspecialidadAsync(
        int idEmpleado, EmpleadoEspecialidadSaveRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> RemoveEspecialidadAsync(
        int idEmpleado, int idEspecialidad, CancellationToken cancellationToken = default);

    Task<ServiceResult<CertificacionDto>> AddCertificacionAsync(
        int idEmpleado, CertificacionSaveRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> RemoveCertificacionAsync(
        int idEmpleado, int idCertificacion, CancellationToken cancellationToken = default);

    Task<ServiceResult<HorarioEmpleadoDto>> AddHorarioAsync(
        int idEmpleado, HorarioEmpleadoSaveRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> RemoveHorarioAsync(
        int idEmpleado, int idHorario, CancellationToken cancellationToken = default);

    Task<ServiceResult<AsistenciaDto>> SaveAsistenciaAsync(
        int idEmpleado, AsistenciaSaveRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<VacacionDto>> AddVacacionAsync(
        int idEmpleado, VacacionSaveRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<VacacionDto>> ChangeVacacionStatusAsync(
        int idEmpleado, int idVacacion, VacacionEstatusRequest request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PuestoDto>> GetPuestosAsync(CancellationToken cancellationToken = default);
    Task<ServiceResult<PuestoDto>> CreatePuestoAsync(
        PuestoSaveRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EspecialidadDto>> GetEspecialidadesAsync(CancellationToken cancellationToken = default);
    Task<ServiceResult<EspecialidadDto>> CreateEspecialidadAsync(
        EspecialidadSaveRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TurnoDto>> GetTurnosAsync(CancellationToken cancellationToken = default);
    Task<ServiceResult<TurnoDto>> CreateTurnoAsync(
        TurnoSaveRequest request, CancellationToken cancellationToken = default);
}
