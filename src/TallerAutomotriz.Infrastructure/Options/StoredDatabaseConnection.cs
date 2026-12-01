namespace TallerAutomotriz.Infrastructure.Options;

/// <summary>
/// Se guarda cifrado con ASP.NET Core Data Protection. La contraseña nunca se escribe en texto plano.
/// </summary>
public sealed class StoredDatabaseConnection
{
    public string Server { get; set; } = string.Empty;
    public string Instance { get; set; } = string.Empty;
    public string Database { get; set; } = string.Empty;
    public string AuthenticationType { get; set; } = "Windows";
    public string? Username { get; set; }
    public string? Password { get; set; }
    public bool Encrypt { get; set; }
    public bool TrustServerCertificate { get; set; } = true;
    public DateTimeOffset SavedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}