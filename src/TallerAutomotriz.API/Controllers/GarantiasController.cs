using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.API.Controllers;

[ApiController]
[Route("api/garantias")]
[Authorize]
public sealed class GarantiasController : ControllerBase
{
    private readonly IGarantiaService _service;

    public GarantiasController(IGarantiaService service) => _service = service;

    [HttpGet]
    [Authorize(Policy = "Permiso:garantias:leer")]
    public async Task<IActionResult> List(
        [FromQuery] string? texto, [FromQuery] string? estatus,
        [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
        => Ok(await _service.ListAsync(texto, estatus, pageNumber, pageSize, cancellationToken));

    [HttpGet("{id:int}")]
    [Authorize(Policy = "Permiso:garantias:leer")]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken = default)
    {
        var dto = await _service.GetAsync(id, cancellationToken);
        return dto is null ? NotFound(new { message = "Garantía no encontrada." }) : Ok(dto);
    }

    [HttpPost]
    [Authorize(Policy = "Permiso:garantias:crear")]
    public async Task<IActionResult> Create([FromBody] GarantiaCreateRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.CreateAsync(request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpPatch("{id:int}/estatus")]
    [Authorize(Policy = "Permiso:garantias:actualizar")]
    public async Task<IActionResult> ChangeStatus(int id, [FromBody] GarantiaEstatusRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.ChangeStatusAsync(id, request.Estatus, cancellationToken);
        return result.Success ? Ok(result.Data) : MapError(result);
    }

    [HttpPost("{id:int}/reclamaciones")]
    [Authorize(Policy = "Permiso:garantias:crear")]
    public async Task<IActionResult> AddReclamacion(int id, [FromBody] ReclamacionCreateRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.AddReclamacionAsync(id, request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpPatch("reclamaciones/{idReclamacion:int}/dictamen")]
    [Authorize(Policy = "Permiso:garantias:actualizar")]
    public async Task<IActionResult> Dictaminar(int idReclamacion, [FromBody] ReclamacionDictamenRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.DictaminarReclamacionAsync(idReclamacion, request, cancellationToken);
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
