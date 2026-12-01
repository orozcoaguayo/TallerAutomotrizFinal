using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.Application.Interfaces;

/// <summary>
/// Operaciones del módulo de vehículos sobre la base de datos existente.
/// </summary>
public interface IVehiculoService
{
    Task<PagedResult<VehiculoDto>> ListAsync(
        string? texto, bool? activo, int? idModelo,
        int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<VehiculoDetalleDto?> GetAsync(int idVehiculo, CancellationToken cancellationToken = default);

    Task<ServiceResult<VehiculoDto>> CreateAsync(VehiculoSaveRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<VehiculoDto>> UpdateAsync(int idVehiculo, VehiculoSaveRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> SetActivoAsync(int idVehiculo, bool activo, CancellationToken cancellationToken = default);

    Task<ServiceResult<PropietarioDto>> CambiarPropietarioAsync(
        int idVehiculo, CambioPropietarioRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PropietarioDto>> GetHistorialPropietariosAsync(
        int idVehiculo, CancellationToken cancellationToken = default);

    Task<ServiceResult<KilometrajeDto>> RegistrarKilometrajeAsync(
        int idVehiculo, KilometrajeSaveRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<KilometrajeDto>> GetHistorialKilometrajeAsync(
        int idVehiculo, CancellationToken cancellationToken = default);

    Task<ServiceResult<DocumentoVehiculoDto>> CreateDocumentoAsync(
        int idVehiculo, DocumentoVehiculoSaveRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> DeleteDocumentoAsync(
        int idVehiculo, int idDocumento, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MarcaVehiculoDto>> GetMarcasAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TipoVehiculoDto>> GetTiposAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ModeloVehiculoDto>> GetModelosAsync(int? idMarca, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UsuarioRegistroDto>> GetUsuariosRegistroAsync(CancellationToken cancellationToken = default);
}
