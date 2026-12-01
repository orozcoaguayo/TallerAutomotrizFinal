using Microsoft.Data.SqlClient;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Enums;
using TallerAutomotriz.Infrastructure.Options;

namespace TallerAutomotriz.Infrastructure.Services;

/// <summary>
/// Único lugar donde se construyen cadenas de conexión. Los controladores nunca lo hacen.
/// </summary>
internal static class SqlConnectionStringFactory
{
    internal static string Build(DatabaseConnectionRequest request, int commandTimeout = 15)
    {
        var dataSource = string.IsNullOrWhiteSpace(request.Instance)
            ? request.Server.Trim()
            : $"{request.Server.Trim()}\\{request.Instance.Trim()}";

        var builder = new SqlConnectionStringBuilder
        {
            DataSource = dataSource,
            InitialCatalog = request.Database.Trim(),
            Encrypt = request.Encrypt,
            TrustServerCertificate = request.TrustServerCertificate,
            ConnectTimeout = 15,
            CommandTimeout = commandTimeout,
            ApplicationName = "TallerAutomotriz.API"
        };

        if (request.AuthenticationType == DatabaseAuthenticationType.SqlServer)
        {
            builder.IntegratedSecurity = false;
            builder.UserID = request.Username?.Trim() ?? string.Empty;
            builder.Password = request.Password ?? string.Empty;
        }
        else
        {
            builder.IntegratedSecurity = true;
        }

        return builder.ConnectionString;
    }

    internal static DatabaseConnectionRequest Parse(string connectionString)
    {
        var builder = new SqlConnectionStringBuilder(connectionString);
        var parts = builder.DataSource.Split('\\', 2, StringSplitOptions.RemoveEmptyEntries);
        var isSqlAuth = !builder.IntegratedSecurity && !string.IsNullOrWhiteSpace(builder.UserID);

        return new DatabaseConnectionRequest
        {
            Server = parts.Length > 0 ? parts[0] : builder.DataSource,
            Instance = parts.Length > 1 ? parts[1] : string.Empty,
            Database = builder.InitialCatalog,
            AuthenticationType = isSqlAuth
                ? DatabaseAuthenticationType.SqlServer
                : DatabaseAuthenticationType.Windows,
            Username = isSqlAuth ? builder.UserID : null,
            Password = isSqlAuth ? builder.Password : null,
            Encrypt = builder.Encrypt,
            TrustServerCertificate = builder.TrustServerCertificate
        };
    }

    internal static DatabaseConnectionRequest ToRequest(StoredDatabaseConnection stored)
    {
        var isSqlAuth = string.Equals(stored.AuthenticationType, "SqlServer", StringComparison.OrdinalIgnoreCase);
        return new DatabaseConnectionRequest
        {
            Server = stored.Server,
            Instance = stored.Instance,
            Database = stored.Database,
            AuthenticationType = isSqlAuth
                ? DatabaseAuthenticationType.SqlServer
                : DatabaseAuthenticationType.Windows,
            Username = isSqlAuth ? stored.Username : null,
            Password = isSqlAuth ? stored.Password : null,
            Encrypt = stored.Encrypt,
            TrustServerCertificate = stored.TrustServerCertificate
        };
    }

    internal static StoredDatabaseConnection ToStored(DatabaseConnectionRequest request) => new()
    {
        Server = request.Server.Trim(),
        Instance = request.Instance.Trim(),
        Database = request.Database.Trim(),
        AuthenticationType = request.AuthenticationType.ToString(),
        Username = request.AuthenticationType == DatabaseAuthenticationType.SqlServer
            ? request.Username?.Trim()
            : null,
        Password = request.AuthenticationType == DatabaseAuthenticationType.SqlServer
            ? request.Password
            : null,
        Encrypt = request.Encrypt,
        TrustServerCertificate = request.TrustServerCertificate,
        SavedAtUtc = DateTimeOffset.UtcNow
    };

    internal static DatabaseConnectionDto ToDto(StoredDatabaseConnection stored, bool isDefault, bool hasPrevious) => new()
    {
        Server = stored.Server,
        Instance = stored.Instance,
        Database = stored.Database,
        AuthenticationType = string.Equals(stored.AuthenticationType, "SqlServer", StringComparison.OrdinalIgnoreCase)
            ? DatabaseAuthenticationType.SqlServer
            : DatabaseAuthenticationType.Windows,
        Username = stored.Username,
        PasswordConfigured = !string.IsNullOrWhiteSpace(stored.Password),
        Encrypt = stored.Encrypt,
        TrustServerCertificate = stored.TrustServerCertificate,
        IsUsingDefaultConfiguration = isDefault,
        PreviousConfigurationAvailable = hasPrevious
    };
}