namespace TallerAutomotriz.Application.DTOs;

/// <summary>
/// Resultado comprensible de una prueba real contra SQL Server.
/// </summary>
public sealed class ConnectionTestResultDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? ServerVersion { get; set; }
    public string? DatabaseName { get; set; }
    public int? TableCount { get; set; }
    public long ElapsedMilliseconds { get; set; }
}