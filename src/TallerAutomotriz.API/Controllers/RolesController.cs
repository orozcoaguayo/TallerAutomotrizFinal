using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.API.Controllers;

[ApiController]
[Route("api/roles")]
[Authorize]
public sealed class RolesController : ControllerBase
{
    private readonly ISeguridadService _service;

    public RolesController(ISeguridadService service) => _service = service;

    [HttpGet]
    [Authorize(Policy = "Permiso:seguridad:leer")]
    public async Task<IActionResult> List(CancellationToken cancellationToken = default)
        => Ok(await _service.ListRolesAsync(cancellationToken));

    [HttpGet("permisos")]
    [Authorize(Policy = "Permiso:seguridad:leer")]
    public async Task<IActionResult> ListPermisos(CancellationToken cancellationToken = default)
        => Ok(await _service.ListPermisosAsync(cancellationToken));

    [HttpGet("{id:int}")]
    [Authorize(Policy = "Permiso:seguridad:leer")]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken = default)
    {
        var role = await _service.GetRoleAsync(id, cancellationToken);
        return role is null ? NotFound(new { message = "Rol no encontrado." }) : Ok(role);
    }

    [HttpPost]
    [Authorize(Policy = "Permiso:seguridad:crear")]
    public async Task<IActionResult> Create([FromBody] RoleSaveRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.CreateRoleAsync(request, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = "Permiso:seguridad:actualizar")]
    public async Task<IActionResult> Update(int id, [FromBody] RoleSaveRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.UpdateRoleAsync(id, request, cancellationToken);
        return result.Success ? Ok(result.Data) : MapError(result);
    }

    [HttpPatch("{id:int}/activo")]
    [Authorize(Policy = "Permiso:seguridad:actualizar")]
    public async Task<IActionResult> SetActivo(int id, [FromBody] ActivoRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.SetRoleActivoAsync(id, request.Activo, cancellationToken);
        return result.Success ? Ok(new { message = "Estado del rol actualizado." }) : MapError(result);
    }

    private IActionResult MapError<T>(ServiceResult<T> result) => result.Status switch
    {
        ServiceStatus.Invalid => BadRequest(new { message = "Validación incorrecta.", errors = result.Errors }),
        ServiceStatus.NotFound => NotFound(new { message = result.Errors.FirstOrDefault() }),
        ServiceStatus.Conflict => Conflict(new { message = result.Errors.FirstOrDefault() }),
        _ => StatusCode(500, new { message = "Error inesperado en el servicio." })
    };
}
