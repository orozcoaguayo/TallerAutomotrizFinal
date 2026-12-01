using TallerAutomotriz.Application.Enums;

namespace TallerAutomotriz.Application.DTOs;

/// <summary>
/// Vista segura de la configuración guardada. No contiene contraseñas ni cadenas completas.
/// </summary>
public sealed class DatabaseConnectionDto
{
    public string Server { get; set; } = string.Empty;

    public string Instance { get; set; } = string.Empty;

    public string Database { get; set; } = string.Empty;

    public DatabaseAuthenticationType AuthenticationType { get; set; }

    public string? Username { get; set; }

    public bool PasswordConfigured { get; set; }

    public bool Encrypt { get; set; }

    public bool TrustServerCertificate { get; set; }

    public bool IsUsingDefaultConfiguration { get; set; }

    public bool PreviousConfigurationAvailable { get; set; }
}
