using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.API.Controllers;

/// <summary>Recepciones de vehículos, con conversión opcional desde cita.</summary>
[ApiController]
[Route("api/recepciones")]
[Authorize]
public sealed class RecepcionesController : ControllerBase
{
    private readonly IRecepcionService _service;

    public RecepcionesController(IRecepcionService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] string? texto,
        [FromQuery] string? estatus,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
        => Ok(await _service.ListAsync(texto, estatus, pageNumber, pageSize, cancellationToken));

    [HttpGet("catalogos/empleados")]
    public async Task<IActionResult> GetEmpleados(CancellationToken cancellationToken = default)
        => Ok(await _service.GetEmpleadosAsync(cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken = default)
    {
        var recepcion = await _service.GetAsync(id, cancellationToken);
        return recepcion is null
            ? NotFound(new { message = "Recepción no encontrada." })
            : Ok(recepcion);
    }

    [HttpPost]
    [Authorize(Policy = "Permiso:recepciones:crear")]
    public async Task<IActionResult> Create(
        [FromBody] RecepcionSaveRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.CreateAsync(request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = "Permiso:recepciones:actualizar")]
    public async Task<IActionResult> Update(
        int id, [FromBody] RecepcionUpdateRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.UpdateAsync(id, request, cancellationToken);
        return result.Success ? Ok(result.Data) : MapError(result);
    }

    [HttpPatch("{id:int}/estatus")]
    [Authorize(Policy = "Permiso:recepciones:actualizar")]
    public async Task<IActionResult> ChangeStatus(
        int id, [FromBody] RecepcionCambioEstatusRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.ChangeStatusAsync(id, request.Estatus, cancellationToken);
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
