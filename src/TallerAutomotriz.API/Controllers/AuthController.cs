using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.API.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ICurrentUserService _currentUser;
    private readonly Microsoft.AspNetCore.Antiforgery.IAntiforgery _antiforgery;

    public AuthController(
        IAuthService authService,
        ICurrentUserService currentUser,
        Microsoft.AspNetCore.Antiforgery.IAntiforgery antiforgery)
    {
        _authService = authService;
        _currentUser = currentUser;
        _antiforgery = antiforgery;
    }

    [HttpGet("csrf")]
    [AllowAnonymous]
    public IActionResult CsrfToken()
    {
        var tokens = _antiforgery.GetAndStoreTokens(HttpContext);
        return Ok(new { requestToken = tokens.RequestToken });
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "desconocida";
        var ua = Request.Headers.UserAgent.ToString();

        var result = await _authService.LoginAsync(request, ip, ua, cancellationToken);
        if (!result.Success || result.User is null)
        {
            if (result.IsLocked)
                return StatusCode(StatusCodes.Status423Locked, new { message = result.ErrorMessage });
            return Unauthorized(new { message = result.ErrorMessage ?? "Credenciales inválidas." });
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, result.User.IdUsuario.ToString()),
            new(ClaimTypes.Name, result.User.Username),
            new(ClaimTypes.Email, result.User.CorreoElectronico)
        };

        if (result.IdSesion.HasValue)
            claims.Add(new Claim("session_id", result.IdSesion.Value.ToString()));
        if (!string.IsNullOrWhiteSpace(result.SessionTokenHash))
            claims.Add(new Claim("session_token_hash", result.SessionTokenHash));

        foreach (var role in result.User.Roles)
            claims.Add(new Claim(ClaimTypes.Role, role));
        foreach (var permiso in result.User.Permisos)
            claims.Add(new Claim("permiso", permiso));

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties { IsPersistent = false });

        return Ok(result.User);
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        if (_currentUser.IdUsuario.HasValue)
            await _authService.LogoutAsync(_currentUser.IdUsuario.Value, _currentUser.IdSesion, _currentUser.IpAddress, cancellationToken);

        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok(new { message = "Sesión cerrada." });
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> Me(CancellationToken cancellationToken)
    {
        if (_currentUser.IdUsuario.HasValue)
        {
            var dbUser = await _authService.GetCurrentUserAsync(_currentUser.IdUsuario.Value, cancellationToken);
            if (dbUser is not null)
                return Ok(dbUser);
        }

        var roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).Distinct().ToList();
        var permisos = User.FindAll("permiso").Select(c => c.Value).Distinct().ToList();
        return Ok(new AuthenticatedUserDto
        {
            IdUsuario = _currentUser.IdUsuario ?? 0,
            Username = User.Identity?.Name ?? string.Empty,
            CorreoElectronico = User.FindFirstValue(ClaimTypes.Email) ?? string.Empty,
            Role = User.IsInRole("Admin") || User.IsInRole("Administrador") ? "Admin" : (roles.FirstOrDefault() ?? "Usuario"),
            Roles = roles,
            Permisos = permisos
        });
    }

    [HttpPost("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword(
        [FromBody] ChangePasswordRequest request,
        CancellationToken cancellationToken)
    {
        if (!_currentUser.IdUsuario.HasValue)
            return BadRequest(new { message = "La cuenta actual no está vinculada a un usuario en base de datos." });

        var result = await _authService.ChangePasswordAsync(
            _currentUser.IdUsuario.Value, request, _currentUser.IpAddress, cancellationToken);

        if (result.Success)
            return Ok(new { message = "Contraseña actualizada correctamente." });

        return result.Status switch
        {
            ServiceStatus.Invalid => BadRequest(new { message = "Validación incorrecta.", errors = result.Errors }),
            ServiceStatus.NotFound => NotFound(new { message = result.Errors.FirstOrDefault() }),
            _ => BadRequest(new { message = result.Errors.FirstOrDefault() ?? "No fue posible cambiar la contraseña." })
        };
    }
}
