using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.API.Controllers;

[ApiController]
[Route("api/auditoria")]
[Authorize]
public sealed class AuditoriaController : ControllerBase
{
    private readonly ISeguridadService _service;

    public AuditoriaController(ISeguridadService service) => _service = service;

    [HttpGet("accesos")]
    [Authorize(Policy = "Permiso:auditoria:leer")]
    public async Task<IActionResult> ListAccesos(
        [FromQuery] string? evento,
        [FromQuery] string? modulo,
        [FromQuery] int? idUsuario,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
        => Ok(await _service.ListBitacoraAccesosAsync(evento, modulo, idUsuario, pageNumber, pageSize, cancellationToken));

    [HttpGet("cambios")]
    [Authorize(Policy = "Permiso:auditoria:leer")]
    public async Task<IActionResult> ListCambios(
        [FromQuery] string? tabla,
        [FromQuery] string? accion,
        [FromQuery] int? idUsuario,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
        => Ok(await _service.ListBitacoraCambiosAsync(tabla, accion, idUsuario, pageNumber, pageSize, cancellationToken));

    [HttpGet("intentos")]
    [Authorize(Policy = "Permiso:auditoria:leer")]
    public async Task<IActionResult> ListIntentos(
        [FromQuery] string? resultado,
        [FromQuery] string? usuario,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
        => Ok(await _service.ListIntentosAccesoAsync(resultado, usuario, pageNumber, pageSize, cancellationToken));

    [HttpGet("sesiones")]
    [Authorize(Policy = "Permiso:auditoria:leer")]
    public async Task<IActionResult> ListSesiones(
        [FromQuery] bool? soloActivas,
        [FromQuery] int? idUsuario,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
        => Ok(await _service.ListSesionesAsync(soloActivas, idUsuario, pageNumber, pageSize, cancellationToken));

    [HttpPost("sesiones/{id:long}/revocar")]
    [Authorize(Policy = "Permiso:seguridad:actualizar")]
    public async Task<IActionResult> RevocarSesion(long id, CancellationToken cancellationToken = default)
    {
        var result = await _service.RevocarSesionAsync(id, cancellationToken);
        return result.Success
            ? Ok(new { message = "Sesión revocada correctamente." })
            : result.Status == ServiceStatus.NotFound
                ? NotFound(new { message = result.Errors.FirstOrDefault() })
                : Conflict(new { message = result.Errors.FirstOrDefault() });
    }
}
