namespace TallerAutomotriz.Application.DTOs;

public sealed class AuthenticatedUserDto
{
    public int IdUsuario { get; set; }
    public string Username { get; set; } = string.Empty;
    public string CorreoElectronico { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public IReadOnlyList<string> Roles { get; set; } = Array.Empty<string>();
    public IReadOnlyList<string> Permisos { get; set; } = Array.Empty<string>();
    public bool RequiereCambioClave { get; set; }
}
