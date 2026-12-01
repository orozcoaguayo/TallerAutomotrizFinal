using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.API.Controllers;

[ApiController]
[Route("api/notificaciones")]
[Authorize]
public sealed class NotificacionesController : ControllerBase
{
    private readonly IReportesNotificacionesService _service;

    public NotificacionesController(IReportesNotificacionesService service) => _service = service;

    [HttpGet("recordatorios")]
    [Authorize(Policy = "Permiso:notificaciones:leer")]
    public async Task<IActionResult> ListRecordatorios(
        [FromQuery] string? estatus, [FromQuery] string? canal,
        [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
        => Ok(await _service.ListRecordatoriosAsync(estatus, canal, pageNumber, pageSize, cancellationToken));

    [HttpPost("recordatorios")]
    [Authorize(Policy = "Permiso:notificaciones:crear")]
    public async Task<IActionResult> CreateRecordatorio(
        [FromBody] RecordatorioCreateRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.CreateRecordatorioAsync(request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpPatch("recordatorios/{id:int}/estatus")]
    [Authorize(Policy = "Permiso:notificaciones:actualizar")]
    public async Task<IActionResult> ChangeRecordatorioEstatus(
        int id, [FromBody] RecordatorioEstatusRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.ChangeRecordatorioEstatusAsync(id, request.Estatus, cancellationToken);
        return result.Success ? Ok(result.Data) : MapError(result);
    }

    [HttpGet("seguimientos")]
    [Authorize(Policy = "Permiso:notificaciones:leer")]
    public async Task<IActionResult> ListSeguimientos(
        [FromQuery] string? estatus, [FromQuery] string? tipo,
        [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
        => Ok(await _service.ListSeguimientosAsync(estatus, tipo, pageNumber, pageSize, cancellationToken));

    [HttpPost("seguimientos")]
    [Authorize(Policy = "Permiso:notificaciones:crear")]
    public async Task<IActionResult> CreateSeguimiento(
        [FromBody] SeguimientoCreateRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.CreateSeguimientoAsync(request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpPatch("seguimientos/{id:int}/estatus")]
    [Authorize(Policy = "Permiso:notificaciones:actualizar")]
    public async Task<IActionResult> ChangeSeguimientoEstatus(
        int id, [FromBody] SeguimientoEstatusRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.ChangeSeguimientoEstatusAsync(id, request, cancellationToken);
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
