using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.Application.Interfaces;

/// <summary>
/// Operaciones del módulo de clientes sobre la base de datos existente.
/// </summary>
public interface IClienteService
{
    Task<PagedResult<ClienteDto>> ListAsync(
        string? texto, bool? activo, string? tipoPersona,
        int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<ClienteDetalleDto?> GetAsync(int idCliente, CancellationToken cancellationToken = default);

    Task<ServiceResult<ClienteDto>> CreateAsync(ClienteSaveRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<ClienteDto>> UpdateAsync(int idCliente, ClienteSaveRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> SetActivoAsync(int idCliente, bool activo, CancellationToken cancellationToken = default);

    Task<ServiceResult<ContactoClienteDto>> CreateContactoAsync(
        int idCliente, ContactoClienteSaveRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> UpdateContactoAsync(
        int idCliente, int idContacto, ContactoClienteSaveRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> DeleteContactoAsync(
        int idCliente, int idContacto, CancellationToken cancellationToken = default);

    Task<ServiceResult<DireccionClienteDto>> CreateDireccionAsync(
        int idCliente, DireccionClienteSaveRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> UpdateDireccionAsync(
        int idCliente, int idDireccion, DireccionClienteSaveRequest request, CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> DeleteDireccionAsync(
        int idCliente, int idDireccion, CancellationToken cancellationToken = default);
}
