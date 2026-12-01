using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.API.Controllers;

/// <summary>
/// Empleados y recursos humanos: puestos, especialidades, certificaciones, horarios,
/// asistencias y ausencias. No modifica el esquema de la base.
/// </summary>
[ApiController]
[Route("api/empleados")]
[Authorize]
public sealed class EmpleadosController : ControllerBase
{
    private readonly IEmpleadoService _service;

    public EmpleadosController(IEmpleadoService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] string? texto,
        [FromQuery] string? estatus,
        [FromQuery] int? idPuesto,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
        => Ok(await _service.ListAsync(texto, estatus, idPuesto, pageNumber, pageSize, cancellationToken));

    [HttpGet("catalogos/puestos")]
    public async Task<IActionResult> GetPuestos(CancellationToken cancellationToken = default)
        => Ok(await _service.GetPuestosAsync(cancellationToken));

    [HttpGet("catalogos/especialidades")]
    public async Task<IActionResult> GetEspecialidades(CancellationToken cancellationToken = default)
        => Ok(await _service.GetEspecialidadesAsync(cancellationToken));

    [HttpGet("catalogos/turnos")]
    public async Task<IActionResult> GetTurnos(CancellationToken cancellationToken = default)
        => Ok(await _service.GetTurnosAsync(cancellationToken));

    [HttpPost("catalogos/puestos")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> CreatePuesto(
        [FromBody] PuestoSaveRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.CreatePuestoAsync(request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpPost("catalogos/especialidades")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> CreateEspecialidad(
        [FromBody] EspecialidadSaveRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.CreateEspecialidadAsync(request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpPost("catalogos/turnos")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> CreateTurno(
        [FromBody] TurnoSaveRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.CreateTurnoAsync(request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken = default)
    {
        var detalle = await _service.GetAsync(id, cancellationToken);
        return detalle is null
            ? NotFound(new { message = "Empleado no encontrado." })
            : Ok(detalle);
    }

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Create(
        [FromBody] EmpleadoSaveRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.CreateAsync(request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Update(
        int id, [FromBody] EmpleadoSaveRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.UpdateAsync(id, request, cancellationToken);
        return result.Success ? Ok(result.Data) : MapError(result);
    }

    [HttpPatch("{id:int}/estatus")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> ChangeStatus(
        int id, [FromBody] EmpleadoEstatusRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.ChangeStatusAsync(id, request, cancellationToken);
        return result.Success ? Ok(result.Data) : MapError(result);
    }

    [HttpPost("{id:int}/especialidades")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> AddEspecialidad(
        int id, [FromBody] EmpleadoEspecialidadSaveRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.AddEspecialidadAsync(id, request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpDelete("{id:int}/especialidades/{idEspecialidad:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> RemoveEspecialidad(
        int id, int idEspecialidad, CancellationToken cancellationToken = default)
    {
        var result = await _service.RemoveEspecialidadAsync(id, idEspecialidad, cancellationToken);
        return result.Success ? NoContent() : MapError(result);
    }

    [HttpPost("{id:int}/certificaciones")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> AddCertificacion(
        int id, [FromBody] CertificacionSaveRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.AddCertificacionAsync(id, request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpDelete("{id:int}/certificaciones/{idCertificacion:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> RemoveCertificacion(
        int id, int idCertificacion, CancellationToken cancellationToken = default)
    {
        var result = await _service.RemoveCertificacionAsync(id, idCertificacion, cancellationToken);
        return result.Success ? NoContent() : MapError(result);
    }

    [HttpPost("{id:int}/horarios")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> AddHorario(
        int id, [FromBody] HorarioEmpleadoSaveRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.AddHorarioAsync(id, request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpDelete("{id:int}/horarios/{idHorario:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> RemoveHorario(
        int id, int idHorario, CancellationToken cancellationToken = default)
    {
        var result = await _service.RemoveHorarioAsync(id, idHorario, cancellationToken);
        return result.Success ? NoContent() : MapError(result);
    }

    [HttpPost("{id:int}/asistencias")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> SaveAsistencia(
        int id, [FromBody] AsistenciaSaveRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.SaveAsistenciaAsync(id, request, cancellationToken);
        return result.Success ? Ok(result.Data) : MapError(result);
    }

    [HttpPost("{id:int}/vacaciones")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> AddVacacion(
        int id, [FromBody] VacacionSaveRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.AddVacacionAsync(id, request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpPatch("{id:int}/vacaciones/{idVacacion:int}/estatus")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> ChangeVacacionStatus(
        int id, int idVacacion, [FromBody] VacacionEstatusRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _service.ChangeVacacionStatusAsync(id, idVacacion, request, cancellationToken);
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
