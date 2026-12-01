using TallerAutomotriz.Application.Enums;

namespace TallerAutomotriz.Application.DTOs;

/// <summary>
/// Datos editables de la conexión. La contraseña es de escritura: nunca se devuelve al frontend.
/// </summary>
public sealed class DatabaseConnectionRequest
{
    public string Server { get; set; } = string.Empty;

    public string Instance { get; set; } = string.Empty;

    public string Database { get; set; } = string.Empty;

    public DatabaseAuthenticationType AuthenticationType { get; set; } = DatabaseAuthenticationType.Windows;

    public string? Username { get; set; }

    public string? Password { get; set; }

    public bool Encrypt { get; set; }

    public bool TrustServerCertificate { get; set; } = true;
}
