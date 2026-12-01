using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.API.Controllers;

/// <summary>
/// Cotizaciones, versiones, conceptos y autorizaciones del cliente.
/// Los importes se calculan con los impuestos de la base; no se modifica el esquema.
/// </summary>
[ApiController]
[Route("api/cotizaciones")]
[Authorize]
public sealed class CotizacionesController : ControllerBase
{
    private readonly ICotizacionService _service;

    public CotizacionesController(ICotizacionService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] int? idOrdenTrabajo,
        [FromQuery] string? estatus,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
        => Ok(await _service.ListAsync(idOrdenTrabajo, estatus, pageNumber, pageSize, cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken = default)
    {
        var detalle = await _service.GetAsync(id, cancellationToken);
        return detalle is null
            ? NotFound(new { message = "Cotización no encontrada." })
            : Ok(detalle);
    }

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Create(
        [FromBody] CotizacionSaveRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.CreateAsync(request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpPatch("{id:int}/estatus")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> ChangeStatus(
        int id, [FromBody] CotizacionEstatusRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.ChangeStatusAsync(id, request, cancellationToken);
        return result.Success ? Ok(result.Data) : MapError(result);
    }

    [HttpPost("{id:int}/versiones")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> AddVersion(
        int id, [FromBody] VersionCotizacionSaveRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.AddVersionAsync(id, request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpPost("{id:int}/versiones/{idVersion:int}/autorizaciones")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> AddAutorizacion(
        int id, int idVersion, [FromBody] AutorizacionCotizacionSaveRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _service.AddAutorizacionAsync(id, idVersion, request, cancellationToken);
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
