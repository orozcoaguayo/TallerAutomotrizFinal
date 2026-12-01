using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.API.Controllers;

/// <summary>
/// Gestión de citas. El conflicto de horarios se valida solo contra id_empleado_asesor.
/// </summary>
[ApiController]
[Route("api/citas")]
[Authorize]
public sealed class CitasController : ControllerBase
{
    private readonly ICitaService _service;

    public CitasController(ICitaService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] string? texto,
        [FromQuery] string? estatus,
        [FromQuery] int? idAsesor,
        [FromQuery] DateTime? desde,
        [FromQuery] DateTime? hasta,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
        => Ok(await _service.ListAsync(texto, estatus, idAsesor, desde, hasta, pageNumber, pageSize, cancellationToken));

    [HttpGet("disponibilidad")]
    public async Task<IActionResult> GetDisponibilidad(
        [FromQuery] int idAsesor,
        [FromQuery] DateTime fechaHoraProgramada,
        [FromQuery] short duracionEstimadaMin,
        [FromQuery] int? idCitaExcluir = null,
        CancellationToken cancellationToken = default)
        => Ok(await _service.GetDisponibilidadAsync(
            idAsesor, fechaHoraProgramada, duracionEstimadaMin, idCitaExcluir, cancellationToken));

    [HttpGet("catalogos/servicios")]
    public async Task<IActionResult> GetServicios(CancellationToken cancellationToken = default)
        => Ok(await _service.GetServiciosAsync(cancellationToken));

    [HttpGet("catalogos/asesores")]
    public async Task<IActionResult> GetAsesores(CancellationToken cancellationToken = default)
        => Ok(await _service.GetAsesoresAsync(cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken = default)
    {
        var detalle = await _service.GetAsync(id, cancellationToken);
        return detalle is null
            ? NotFound(new { message = "Cita no encontrada." })
            : Ok(detalle);
    }

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Create(
        [FromBody] CitaSaveRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.CreateAsync(request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Update(
        int id, [FromBody] CitaSaveRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.UpdateAsync(id, request, cancellationToken);
        return result.Success ? Ok(result.Data) : MapError(result);
    }

    /// <summary>Cancela, confirma, marca atendida o no_asistio.</summary>
    [HttpPatch("{id:int}/estatus")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> ChangeStatus(
        int id, [FromBody] CitaCambioEstatusRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.ChangeStatusAsync(id, request, cancellationToken);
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
