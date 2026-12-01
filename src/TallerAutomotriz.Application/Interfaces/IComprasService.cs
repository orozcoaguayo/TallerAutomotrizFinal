using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.Application.Interfaces;

public interface IComprasService
{
    Task<PagedResult<ProveedorDto>> ListProveedoresAsync(string? texto, string? estatus, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<ProveedorDto?> GetProveedorAsync(int idProveedor, CancellationToken cancellationToken = default);
    Task<ServiceResult<ProveedorDto>> CreateProveedorAsync(ProveedorSaveRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<ProveedorDto>> UpdateProveedorAsync(int idProveedor, ProveedorSaveRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> ChangeProveedorEstatusAsync(int idProveedor, string estatus, CancellationToken cancellationToken = default);
    Task<ServiceResult<ContactoProveedorDto>> AddContactoProveedorAsync(int idProveedor, ContactoProveedorSaveRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> DeleteContactoProveedorAsync(int idProveedor, int idContacto, CancellationToken cancellationToken = default);

    Task<PagedResult<OrdenCompraDto>> ListOrdenesCompraAsync(string? texto, string? estatus, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<OrdenCompraDto?> GetOrdenCompraAsync(int idOrdenCompra, CancellationToken cancellationToken = default);
    Task<ServiceResult<OrdenCompraDto>> CreateOrdenCompraAsync(OrdenCompraCreateRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<OrdenCompraDto>> ChangeOrdenCompraEstatusAsync(int idOrdenCompra, string estatus, CancellationToken cancellationToken = default);

    Task<PagedResult<RecepcionCompraDto>> ListRecepcionesCompraAsync(int? idOrdenCompra, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<ServiceResult<RecepcionCompraDto>> CreateRecepcionCompraAsync(RecepcionCompraCreateRequest request, CancellationToken cancellationToken = default);
}
