using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.API.Controllers;

/// <summary>
/// Diagnósticos, fallas detectadas, resultados de pruebas y observaciones.
/// No modifica el esquema de la base de datos.
/// </summary>
[ApiController]
[Route("api/diagnosticos")]
[Authorize]
public sealed class DiagnosticosController : ControllerBase
{
    private readonly IDiagnosticoService _service;

    public DiagnosticosController(IDiagnosticoService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] int? idOrdenTrabajo,
        [FromQuery] string? estatus,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
        => Ok(await _service.ListAsync(idOrdenTrabajo, estatus, pageNumber, pageSize, cancellationToken));

    [HttpGet("catalogos/fallas")]
    public async Task<IActionResult> GetCatalogoFallas(CancellationToken cancellationToken = default)
        => Ok(await _service.GetCatalogoFallasAsync(cancellationToken));

    [HttpGet("catalogos/pruebas")]
    public async Task<IActionResult> GetPruebas(CancellationToken cancellationToken = default)
        => Ok(await _service.GetPruebasAsync(cancellationToken));

    [HttpGet("catalogos/unidades-medida")]
    public async Task<IActionResult> GetUnidadesMedida(CancellationToken cancellationToken = default)
        => Ok(await _service.GetUnidadesMedidaAsync(cancellationToken));

    [HttpGet("catalogos/impuestos")]
    public async Task<IActionResult> GetImpuestos(CancellationToken cancellationToken = default)
        => Ok(await _service.GetImpuestosAsync(cancellationToken));

    [HttpGet("catalogos/servicios")]
    public async Task<IActionResult> GetServicios(CancellationToken cancellationToken = default)
        => Ok(await _service.GetServiciosAsync(cancellationToken));

    [HttpPost("catalogos/fallas")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> CreateCatalogoFalla(
        [FromBody] CatalogoFallaSaveRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.CreateCatalogoFallaAsync(request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpPost("catalogos/pruebas")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> CreatePrueba(
        [FromBody] PruebaDiagnosticoSaveRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.CreatePruebaAsync(request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken = default)
    {
        var detalle = await _service.GetAsync(id, cancellationToken);
        return detalle is null
            ? NotFound(new { message = "Diagnóstico no encontrado." })
            : Ok(detalle);
    }

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Create(
        [FromBody] DiagnosticoSaveRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.CreateAsync(request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Update(
        int id, [FromBody] DiagnosticoUpdateRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.UpdateAsync(id, request, cancellationToken);
        return result.Success ? Ok(result.Data) : MapError(result);
    }

    [HttpPatch("{id:int}/estatus")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> ChangeStatus(
        int id, [FromBody] DiagnosticoEstatusRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.ChangeStatusAsync(id, request, cancellationToken);
        return result.Success ? Ok(result.Data) : MapError(result);
    }

    [HttpPost("{id:int}/fallas")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> AddFalla(
        int id, [FromBody] DiagnosticoFallaSaveRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.AddFallaAsync(id, request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpDelete("{id:int}/fallas/{idDiagnosticoFalla:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> RemoveFalla(
        int id, int idDiagnosticoFalla, CancellationToken cancellationToken = default)
    {
        var result = await _service.RemoveFallaAsync(id, idDiagnosticoFalla, cancellationToken);
        return result.Success ? NoContent() : MapError(result);
    }

    [HttpPost("{id:int}/resultados")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> AddResultado(
        int id, [FromBody] ResultadoPruebaSaveRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.AddResultadoAsync(id, request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpDelete("{id:int}/resultados/{idResultado:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> RemoveResultado(
        int id, int idResultado, CancellationToken cancellationToken = default)
    {
        var result = await _service.RemoveResultadoAsync(id, idResultado, cancellationToken);
        return result.Success ? NoContent() : MapError(result);
    }

    [HttpPost("{id:int}/observaciones")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> AddObservacion(
        int id, [FromBody] ObservacionDiagnosticoSaveRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _service.AddObservacionAsync(id, request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpDelete("{id:int}/observaciones/{idObservacion:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> RemoveObservacion(
        int id, int idObservacion, CancellationToken cancellationToken = default)
    {
        var result = await _service.RemoveObservacionAsync(id, idObservacion, cancellationToken);
        return result.Success ? NoContent() : MapError(result);
    }

    private IActionResult MapError<T>(ServiceResult<T> result) => result.Status switch
    {
        ServiceStatus.Invalid => BadRequest(new { message = "Validación incorrecta.", errors = result.Errors }),
        ServiceStatus.NotFound => NotFound(new { message = result.Errors.FirstOrDefault() }),
        ServiceStatus.Conflict => Conflict(new { message = result.Errors.FirstOrDefault() }),
        _ => StatusCode(500, new { message = "Error inesperado en el servicio." })
    };
}
