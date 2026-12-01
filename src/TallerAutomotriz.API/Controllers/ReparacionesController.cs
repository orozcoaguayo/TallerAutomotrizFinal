using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.API.Controllers;

[ApiController]
[Route("api/reparaciones")]
[Authorize]
public sealed class ReparacionesController : ControllerBase
{
    private readonly IReparacionService _service;
    private readonly ICurrentUserService _currentUser;

    public ReparacionesController(IReparacionService service, ICurrentUserService currentUser)
    {
        _service = service;
        _currentUser = currentUser;
    }

    [HttpGet("orden-servicios")]
    [Authorize(Policy = "Permiso:reparaciones:leer")]
    public async Task<IActionResult> ListOrdenServicios(
        [FromQuery] string? texto,
        [FromQuery] int? idOrdenTrabajo,
        [FromQuery] string? estatus,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
        => Ok(await _service.ListOrdenServiciosAsync(texto, idOrdenTrabajo, estatus, pageNumber, pageSize, cancellationToken));

    [HttpGet("orden-servicios/{id:int}")]
    [Authorize(Policy = "Permiso:reparaciones:leer")]
    public async Task<IActionResult> GetOrdenServicio(int id, CancellationToken cancellationToken = default)
    {
        var dto = await _service.GetOrdenServicioAsync(id, cancellationToken);
        return dto is null ? NotFound(new { message = "Servicio de orden no encontrado." }) : Ok(dto);
    }

    [HttpPost("orden-servicios")]
    [Authorize(Policy = "Permiso:reparaciones:crear")]
    public async Task<IActionResult> CreateOrdenServicio(
        [FromBody] OrdenServicioCreateRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.CreateOrdenServicioAsync(request, _currentUser.IdUsuario ?? 0, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpPatch("orden-servicios/{id:int}/estatus")]
    [Authorize(Policy = "Permiso:reparaciones:actualizar")]
    public async Task<IActionResult> ChangeOrdenServicioStatus(
        int id, [FromBody] ReparacionEstatusRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.ChangeOrdenServicioStatusAsync(id, request, _currentUser.IdUsuario ?? 0, cancellationToken);
        return result.Success ? Ok(result.Data) : MapError(result);
    }

    [HttpPost("orden-servicios/{id:int}/operaciones")]
    [Authorize(Policy = "Permiso:reparaciones:crear")]
    public async Task<IActionResult> AddOperacion(
        int id, [FromBody] OperacionReparacionCreateRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.AddOperacionAsync(id, request, _currentUser.IdUsuario ?? 0, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpPatch("operaciones/{id:int}/estatus")]
    [Authorize(Policy = "Permiso:reparaciones:actualizar")]
    public async Task<IActionResult> ChangeOperacionStatus(
        int id, [FromBody] ReparacionEstatusRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.ChangeOperacionStatusAsync(id, request, _currentUser.IdUsuario ?? 0, cancellationToken);
        return result.Success ? Ok(result.Data) : MapError(result);
    }

    [HttpPost("operaciones/{id:int}/tareas")]
    [Authorize(Policy = "Permiso:reparaciones:crear")]
    public async Task<IActionResult> AddTarea(
        int id, [FromBody] TareaReparacionCreateRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.AddTareaAsync(id, request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpPatch("tareas/{id:int}/estatus")]
    [Authorize(Policy = "Permiso:reparaciones:actualizar")]
    public async Task<IActionResult> ChangeTareaStatus(
        int id, [FromBody] ReparacionEstatusRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.ChangeTareaStatusAsync(id, request, cancellationToken);
        return result.Success ? Ok(result.Data) : MapError(result);
    }

    [HttpPost("tareas/{id:int}/empleados")]
    [Authorize(Policy = "Permiso:reparaciones:actualizar")]
    public async Task<IActionResult> AssignEmpleado(
        int id, [FromBody] TareaEmpleadoCreateRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.AssignEmpleadoToTareaAsync(id, request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpPost("tareas-empleados/{id:int}/tiempos")]
    [Authorize(Policy = "Permiso:reparaciones:actualizar")]
    public async Task<IActionResult> AddTiempo(
        int id, [FromBody] TiempoTrabajoCreateRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.AddTiempoTrabajoAsync(id, request, cancellationToken);
        return result.Success ? StatusCode(201, new { idTiempoTrabajo = result.Data }) : MapError(result);
    }

    [HttpGet("ordenes/{idOrden:int}/pruebas-calidad")]
    [Authorize(Policy = "Permiso:reparaciones:leer")]
    public async Task<IActionResult> ListPruebasCalidad(int idOrden, CancellationToken cancellationToken = default)
        => Ok(await _service.ListPruebasCalidadAsync(idOrden, cancellationToken));

    [HttpPost("ordenes/{idOrden:int}/pruebas-calidad")]
    [Authorize(Policy = "Permiso:reparaciones:crear")]
    public async Task<IActionResult> AddPruebaCalidad(
        int idOrden, [FromBody] PruebaCalidadCreateRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.AddPruebaCalidadAsync(idOrden, request, cancellationToken);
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
