namespace TallerAutomotriz.Application.DTOs;

public sealed class AdminSetupRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}