using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.API.Controllers;

[ApiController]
[Route("api/compras")]
[Authorize]
public sealed class ComprasController : ControllerBase
{
    private readonly IComprasService _service;

    public ComprasController(IComprasService service) => _service = service;

    // --- Proveedores ---
    [HttpGet("proveedores")]
    [Authorize(Policy = "Permiso:compras:leer")]
    public async Task<IActionResult> ListProveedores(
        [FromQuery] string? texto, [FromQuery] string? estatus,
        [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
        => Ok(await _service.ListProveedoresAsync(texto, estatus, pageNumber, pageSize, cancellationToken));

    [HttpGet("proveedores/{id:int}")]
    [Authorize(Policy = "Permiso:compras:leer")]
    public async Task<IActionResult> GetProveedor(int id, CancellationToken cancellationToken = default)
    {
        var dto = await _service.GetProveedorAsync(id, cancellationToken);
        return dto is null ? NotFound(new { message = "Proveedor no encontrado." }) : Ok(dto);
    }

    [HttpPost("proveedores")]
    [Authorize(Policy = "Permiso:compras:crear")]
    public async Task<IActionResult> CreateProveedor([FromBody] ProveedorSaveRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.CreateProveedorAsync(request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpPut("proveedores/{id:int}")]
    [Authorize(Policy = "Permiso:compras:actualizar")]
    public async Task<IActionResult> UpdateProveedor(int id, [FromBody] ProveedorSaveRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.UpdateProveedorAsync(id, request, cancellationToken);
        return result.Success ? Ok(result.Data) : MapError(result);
    }

    [HttpPatch("proveedores/{id:int}/estatus")]
    [Authorize(Policy = "Permiso:compras:actualizar")]
    public async Task<IActionResult> ChangeProveedorEstatus(int id, [FromBody] ProveedorEstatusRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.ChangeProveedorEstatusAsync(id, request.Estatus, cancellationToken);
        return result.Success ? Ok(new { message = "Estatus del proveedor actualizado." }) : MapError(result);
    }

    [HttpPost("proveedores/{id:int}/contactos")]
    [Authorize(Policy = "Permiso:compras:actualizar")]
    public async Task<IActionResult> AddContactoProveedor(int id, [FromBody] ContactoProveedorSaveRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.AddContactoProveedorAsync(id, request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpDelete("proveedores/{id:int}/contactos/{contactoId:int}")]
    [Authorize(Policy = "Permiso:compras:eliminar")]
    public async Task<IActionResult> DeleteContactoProveedor(int id, int contactoId, CancellationToken cancellationToken = default)
    {
        var result = await _service.DeleteContactoProveedorAsync(id, contactoId, cancellationToken);
        return result.Success ? Ok(new { message = "Contacto eliminado." }) : MapError(result);
    }

    // --- Órdenes de compra ---
    [HttpGet("ordenes")]
    [Authorize(Policy = "Permiso:compras:leer")]
    public async Task<IActionResult> ListOrdenesCompra(
        [FromQuery] string? texto, [FromQuery] string? estatus,
        [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
        => Ok(await _service.ListOrdenesCompraAsync(texto, estatus, pageNumber, pageSize, cancellationToken));

    [HttpGet("ordenes/{id:int}")]
    [Authorize(Policy = "Permiso:compras:leer")]
    public async Task<IActionResult> GetOrdenCompra(int id, CancellationToken cancellationToken = default)
    {
        var dto = await _service.GetOrdenCompraAsync(id, cancellationToken);
        return dto is null ? NotFound(new { message = "Orden de compra no encontrada." }) : Ok(dto);
    }

    [HttpPost("ordenes")]
    [Authorize(Policy = "Permiso:compras:crear")]
    public async Task<IActionResult> CreateOrdenCompra([FromBody] OrdenCompraCreateRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.CreateOrdenCompraAsync(request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpPatch("ordenes/{id:int}/estatus")]
    [Authorize(Policy = "Permiso:compras:actualizar")]
    public async Task<IActionResult> ChangeOrdenCompraEstatus(int id, [FromBody] OrdenCompraEstatusRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.ChangeOrdenCompraEstatusAsync(id, request.Estatus, cancellationToken);
        return result.Success ? Ok(result.Data) : MapError(result);
    }

    // --- Recepciones de mercancía ---
    [HttpGet("recepciones")]
    [Authorize(Policy = "Permiso:compras:leer")]
    public async Task<IActionResult> ListRecepciones(
        [FromQuery] int? idOrdenCompra, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
        => Ok(await _service.ListRecepcionesCompraAsync(idOrdenCompra, pageNumber, pageSize, cancellationToken));

    [HttpPost("recepciones")]
    [Authorize(Policy = "Permiso:compras:crear")]
    public async Task<IActionResult> CreateRecepcion([FromBody] RecepcionCompraCreateRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.CreateRecepcionCompraAsync(request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    private IActionResult MapError<T>(ServiceResult<T> result) => result.Status switch
    {
        ServiceStatus.Invalid => BadRequest(new { message = "Validación incorrecta.", errors = result.Errors }),
        ServiceStatus.NotFound => NotFound(new { message = result.Errors.FirstOrDefault() }),
        ServiceStatus.Conflict => Conflict(new { message = result.Errors.FirstOrDefault() }),
        _ => StatusCode(500, new { message = "Error inesperado en el servicio." })
    };
}
