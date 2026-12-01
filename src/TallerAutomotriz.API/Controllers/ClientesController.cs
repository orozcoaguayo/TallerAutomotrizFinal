using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.API.Controllers;

/// <summary>
/// Gestión de clientes y sus contactos/direcciones. Las lecturas requieren sesión;
/// las escrituras requieren además el rol Admin.
/// </summary>
[ApiController]
[Route("api/clientes")]
[Authorize]
public sealed class ClientesController : ControllerBase
{
    private readonly IClienteService _service;

    public ClientesController(IClienteService service) => _service = service;

    /// <summary>Lista paginada de clientes con filtros opcionales.</summary>
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] string? texto,
        [FromQuery] bool? activo,
        [FromQuery] string? tipoPersona,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
        => Ok(await _service.ListAsync(texto, activo, tipoPersona, pageNumber, pageSize, cancellationToken));

    /// <summary>Detalle de cliente con contactos, direcciones y saldo calculado.</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken = default)
    {
        var detalle = await _service.GetAsync(id, cancellationToken);
        return detalle is null
            ? NotFound(new { message = "Cliente no encontrado." })
            : Ok(detalle);
    }

    /// <summary>Alta de cliente. FechaRegistro y Activo los asigna el servidor.</summary>
    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Create(
        [FromBody] ClienteSaveRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.CreateAsync(request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    /// <summary>Edición de cliente. No modifica FechaRegistro ni Activo.</summary>
    [HttpPut("{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Update(
        int id, [FromBody] ClienteSaveRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.UpdateAsync(id, request, cancellationToken);
        return result.Success ? Ok(result.Data) : MapError(result);
    }

    /// <summary>Activación o desactivación lógica usando la columna activo existente.</summary>
    [HttpPatch("{id:int}/activo")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> SetActivo(
        int id, [FromBody] ActivoRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.SetActivoAsync(id, request.Activo, cancellationToken);
        return result.Success ? Ok(new { message = "Estado actualizado." }) : MapError(result);
    }

    /// <summary>Contactos del cliente: aquí se guardan correos y teléfonos.</summary>
    [HttpGet("{id:int}/contactos")]
    public async Task<IActionResult> GetContactos(int id, CancellationToken cancellationToken = default)
    {
        var detalle = await _service.GetAsync(id, cancellationToken);
        return detalle is null
            ? NotFound(new { message = "Cliente no encontrado." })
            : Ok(detalle.Contactos);
    }

    [HttpPost("{id:int}/contactos")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> CreateContacto(
        int id, [FromBody] ContactoClienteSaveRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.CreateContactoAsync(id, request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpPut("{id:int}/contactos/{contactoId:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> UpdateContacto(
        int id, int contactoId, [FromBody] ContactoClienteSaveRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _service.UpdateContactoAsync(id, contactoId, request, cancellationToken);
        return result.Success ? Ok(new { message = "Contacto actualizado." }) : MapError(result);
    }

    [HttpDelete("{id:int}/contactos/{contactoId:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> DeleteContacto(
        int id, int contactoId, CancellationToken cancellationToken = default)
    {
        var result = await _service.DeleteContactoAsync(id, contactoId, cancellationToken);
        return result.Success ? Ok(new { message = "Contacto eliminado." }) : MapError(result);
    }

    /// <summary>Direcciones del cliente (fiscal, particular o entrega).</summary>
    [HttpGet("{id:int}/direcciones")]
    public async Task<IActionResult> GetDirecciones(int id, CancellationToken cancellationToken = default)
    {
        var detalle = await _service.GetAsync(id, cancellationToken);
        return detalle is null
            ? NotFound(new { message = "Cliente no encontrado." })
            : Ok(detalle.Direcciones);
    }

    [HttpPost("{id:int}/direcciones")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> CreateDireccion(
        int id, [FromBody] DireccionClienteSaveRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.CreateDireccionAsync(id, request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpPut("{id:int}/direcciones/{direccionId:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> UpdateDireccion(
        int id, int direccionId, [FromBody] DireccionClienteSaveRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _service.UpdateDireccionAsync(id, direccionId, request, cancellationToken);
        return result.Success ? Ok(new { message = "Dirección actualizada." }) : MapError(result);
    }

    [HttpDelete("{id:int}/direcciones/{direccionId:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> DeleteDireccion(
        int id, int direccionId, CancellationToken cancellationToken = default)
    {
        var result = await _service.DeleteDireccionAsync(id, direccionId, cancellationToken);
        return result.Success ? Ok(new { message = "Dirección eliminada." }) : MapError(result);
    }

    private IActionResult MapError<T>(ServiceResult<T> result) => result.Status switch
    {
        ServiceStatus.Invalid => BadRequest(new { message = "Validación incorrecta.", errors = result.Errors }),
        ServiceStatus.NotFound => NotFound(new { message = result.Errors.FirstOrDefault() }),
        ServiceStatus.Conflict => Conflict(new { message = result.Errors.FirstOrDefault() }),
        _ => StatusCode(500, new { message = "Error inesperado en el servicio." })
    };
}
