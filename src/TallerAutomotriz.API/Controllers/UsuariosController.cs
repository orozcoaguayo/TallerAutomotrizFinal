using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.API.Controllers;

[ApiController]
[Route("api/usuarios")]
[Authorize]
public sealed class UsuariosController : ControllerBase
{
    private readonly ISeguridadService _service;
    private readonly ICurrentUserService _currentUser;

    public UsuariosController(ISeguridadService service, ICurrentUserService currentUser)
    {
        _service = service;
        _currentUser = currentUser;
    }

    [HttpGet]
    [Authorize(Policy = "Permiso:seguridad:leer")]
    public async Task<IActionResult> List(
        [FromQuery] string? texto,
        [FromQuery] bool? activo,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
        => Ok(await _service.ListUsuariosAsync(texto, activo, pageNumber, pageSize, cancellationToken));

    [HttpGet("{id:int}")]
    [Authorize(Policy = "Permiso:seguridad:leer")]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken = default)
    {
        var usuario = await _service.GetUsuarioAsync(id, cancellationToken);
        return usuario is null ? NotFound(new { message = "Usuario no encontrado." }) : Ok(usuario);
    }

    [HttpPost]
    [Authorize(Policy = "Permiso:seguridad:crear")]
    public async Task<IActionResult> Create(
        [FromBody] UsuarioCreateRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.CreateUsuarioAsync(request, _currentUser.IdUsuario ?? 0, cancellationToken);
        return result.Success ? StatusCode(201, result.Data) : MapError(result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = "Permiso:seguridad:actualizar")]
    public async Task<IActionResult> Update(
        int id, [FromBody] UsuarioUpdateRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.UpdateUsuarioAsync(id, request, _currentUser.IdUsuario ?? 0, cancellationToken);
        return result.Success ? Ok(result.Data) : MapError(result);
    }

    [HttpPatch("{id:int}/activo")]
    [Authorize(Policy = "Permiso:seguridad:actualizar")]
    public async Task<IActionResult> SetActivo(
        int id, [FromBody] ActivoRequest request, CancellationToken cancellationToken = default)
    {
        if (_currentUser.IdUsuario == id && !request.Activo)
            return Conflict(new { message = "No puede desactivar su propia cuenta en sesión." });

        var result = await _service.SetUsuarioActivoAsync(id, request.Activo, cancellationToken);
        return result.Success ? Ok(new { message = "Estado del usuario actualizado." }) : MapError(result);
    }

    [HttpPost("{id:int}/reset-password")]
    [Authorize(Policy = "Permiso:seguridad:actualizar")]
    public async Task<IActionResult> ResetPassword(
        int id, [FromBody] ResetPasswordRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _service.ResetPasswordAsync(id, request, cancellationToken);
        return result.Success ? Ok(new { message = "Contraseña restablecida." }) : MapError(result);
    }

    [HttpPost("{id:int}/desbloquear")]
    [Authorize(Policy = "Permiso:seguridad:actualizar")]
    public async Task<IActionResult> Unlock(int id, CancellationToken cancellationToken = default)
    {
        var result = await _service.UnlockUsuarioAsync(id, cancellationToken);
        return result.Success ? Ok(new { message = "Usuario desbloqueado." }) : MapError(result);
    }

    private IActionResult MapError<T>(ServiceResult<T> result) => result.Status switch
    {
        ServiceStatus.Invalid => BadRequest(new { message = "Validación incorrecta.", errors = result.Errors }),
        ServiceStatus.NotFound => NotFound(new { message = result.Errors.FirstOrDefault() }),
        ServiceStatus.Conflict => Conflict(new { message = result.Errors.FirstOrDefault() }),
        _ => StatusCode(500, new { message = "Error inesperado en el servicio." })
    };
}
