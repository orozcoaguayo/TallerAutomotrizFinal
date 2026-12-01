using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Enums;
using TallerAutomotriz.Application.Interfaces;

namespace TallerAutomotriz.API.Controllers;

[ApiController]
[Route("api/setup")]
public sealed class SetupController : ControllerBase
{
    private readonly IAuthService _authService;

    public SetupController(IAuthService authService) => _authService = authService;

    /// <summary>
    /// Inicialización segura del primer administrador. Requiere TallerAutomotriz:SetupToken.
    /// </summary>
    [HttpPost("admin")]
    [AllowAnonymous]
    public async Task<IActionResult> CreateAdmin(
        [FromHeader(Name = "X-Setup-Token")] string? setupToken,
        [FromBody] AdminSetupRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _authService.CreateInitialAdminAsync(
            setupToken ?? string.Empty, request.Username, request.Password, cancellationToken);

        return result switch
        {
            AdminCreationResult.Created => StatusCode(StatusCodes.Status201Created,
                new { message = "Administrador creado. Ya puede iniciar sesión." }),
            AdminCreationResult.AlreadyExists => Conflict(
                new { message = "El administrador inicial ya fue creado." }),
            AdminCreationResult.InvalidSetupToken => Unauthorized(
                new { message = "Token de configuración inválido." }),
            _ => BadRequest(new { message = "Datos inválidos. El usuario es obligatorio y la contraseña debe tener al menos 8 caracteres." })
        };
    }
}
