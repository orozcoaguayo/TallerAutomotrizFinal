using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using TallerAutomotriz.Application.Interfaces;

namespace TallerAutomotriz.Infrastructure.Security;

public sealed class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        => _httpContextAccessor = httpContextAccessor;

    private ClaimsPrincipal? Principal => _httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

    public int? IdUsuario
    {
        get
        {
            var raw = Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(raw, out var id) && id > 0 ? id : null;
        }
    }

    public long? IdSesion
    {
        get
        {
            var raw = Principal?.FindFirstValue("session_id");
            return long.TryParse(raw, out var id) && id > 0 ? id : null;
        }
    }

    public string Username => Principal?.Identity?.Name ?? string.Empty;

    public string IpAddress
    {
        get
        {
            var ip = _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString();
            if (string.IsNullOrWhiteSpace(ip)) return "desconocida";
            return ip.Length > 45 ? ip[..45] : ip;
        }
    }

    public string? UserAgent
    {
        get
        {
            var ua = _httpContextAccessor.HttpContext?.Request.Headers.UserAgent.ToString();
            if (string.IsNullOrWhiteSpace(ua)) return null;
            return ua.Length > 250 ? ua[..250] : ua;
        }
    }

    public bool IsAdmin =>
        Principal?.IsInRole("Admin") == true ||
        Principal?.IsInRole("Administrador") == true;

    public bool HasPermission(string clavePermiso)
    {
        if (!IsAuthenticated) return false;
        if (IsAdmin) return true;
        return Principal?.HasClaim("permiso", clavePermiso) == true;
    }
}
