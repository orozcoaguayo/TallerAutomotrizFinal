using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.API.Controllers;

/// <summary>
/// Órdenes de trabajo: apertura desde recepción, historial de estados y asignaciones.
/// No incluye totales, IVA ni timbrado.
/// </summary>
[ApiController]
[Route("api/ordenes")]
[Authorize]
public sealed class OrdenesController : ControllerBase
{
    private readonly IOrdenService _service;
    private readonly ICurrentUserService _currentUser;

    public OrdenesController(IOrdenService service, ICurrentUserService currentUser)
    {
        _service = service;
        _currentUser = currentUser;
    }

    [HttpGet]
    [Authorize(Policy = "Permiso:ordenes_trabajo:leer")]
    public async Task<IActionResult> List(
        [FromQuery] string? texto,
        [FromQuery] int? idEstadoOrden,
        [FromQuery] string? prioridad,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
        => Ok(await _service.ListAsync(texto, idEstadoOrden, prioridad, pageNumber, pageSize, cancellationToken));

    [HttpGet("catalogos/estados")]
    public async Task<IActionResult> GetEstados(CancellationToken cancellationToken = default)
        => Ok(await _service.GetEstadosAsync(cancellationToken));

    [HttpGet("catalogos/empleados")]
    public async Task<IActionResult> GetEmpleados(CancellationToken cancellationToken = default)
        => Ok(await _service.GetEmpleadosAsync(cancellationToken));

    [HttpGet("catalogos/usuarios")]
    public async Task<IActionResult> GetUsuarios(CancellationToken cancellationToken = default)
        => Ok(await _service.GetUsuariosAsync(cancellationToken));

    [HttpGet("catalogos/recepciones-sin-orden")]
    public async Task<IActionResult> GetRecepcionesSinOrden(CancellationToken cancellationToken = default)
        => Ok(await _service.GetRecepcionesSinOrdenAsync(cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken = default)
    {
        var detalle = await _service.GetAsync(id, cancellationToken);
        return detalle is null
            ? NotFound(new { message = "Orden de trabajo no encontrada." })
            : Ok(detalle);
    }

    [HttpGet("{id:int}/historial")]
    public async Task<IActionResult> GetHistorial(int id, CancellationToken cancellationToken = default)
        => Ok(await _service.GetHistorialAsync(id, cancellationToken));

    [HttpGet("{id:int}/asignaciones")]
    public async Task<IActionResult> GetAsignaciones(int id, CancellationToken cancellationToken = default)
        => Ok(await _service.GetAsignacionesAsync(id, cancellationToken));

    [HttpPost("desde-recepcion")]
    [Authorize(Policy = "Permiso:ordenes_trabajo:crear")]
    public async Task<IActionResult> CreateFromRecepcion(
        [FromBody] OrdenCreacionRequest request, CancellationToken cancellationToken = default)
    {
        if (_currentUser.IdUsuario is > 0)
            request.IdUsuario = _currentUser.IdUsuario.Value;

        var result = await _service.CreateFromRecepcionAsync(request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = "Permiso:ordenes_trabajo:actualizar")]
    public async Task<IActionResult> Update(
        int id, [FromBody] OrdenUpdateRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.UpdateAsync(id, request, cancellationToken);
        return result.Success ? Ok(result.Data) : MapError(result);
    }

    [HttpPatch("{id:int}/estado")]
    [Authorize(Policy = "Permiso:ordenes_trabajo:actualizar")]
    public async Task<IActionResult> ChangeStatus(
        int id, [FromBody] OrdenCambioEstadoRequest request, CancellationToken cancellationToken = default)
    {
        if (_currentUser.IdUsuario is > 0)
            request.IdUsuario = _currentUser.IdUsuario.Value;

        var result = await _service.ChangeStatusAsync(id, request, cancellationToken);
        return result.Success ? Ok(result.Data) : MapError(result);
    }

    [HttpPost("{id:int}/asignaciones")]
    [Authorize(Policy = "Permiso:ordenes_trabajo:actualizar")]
    public async Task<IActionResult> Assign(
        int id, [FromBody] AsignacionOrdenSaveRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.AssignAsync(id, request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    /// <summary>Libera una asignación; no elimina la fila histórica.</summary>
    [HttpDelete("{id:int}/asignaciones/{asignacionId:int}")]
    [Authorize(Policy = "Permiso:ordenes_trabajo:actualizar")]
    public async Task<IActionResult> Release(
        int id, int asignacionId, CancellationToken cancellationToken = default)
    {
        var result = await _service.ReleaseAsync(id, asignacionId, cancellationToken);
        return result.Success ? Ok(result.Data) : MapError(result);
    }

    private IActionResult MapError<T>(ServiceResult<T> result) => result.Status switch
    {
        ServiceStatus.Invalid => BadRequest(new { message = "Validación incorrecta.", errors = result.Errors }),
        ServiceStatus.NotFound => NotFound(new { message = result.Errors.FirstOrDefault() }),
        ServiceStatus.Conflict => Conflict(new { message = result.Errors.FirstOrDefault() }),
        _ => StatusCode(500, new { message = "Error inesperado en el servicio." })
    };
}
