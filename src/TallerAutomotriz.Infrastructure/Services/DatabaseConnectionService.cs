using System.Diagnostics;
using Microsoft.Data.SqlClient;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;

namespace TallerAutomotriz.Infrastructure.Services;

/// <summary>
/// Realiza pruebas reales contra SQL Server. No ejecuta SQL arbitrario recibido desde la interfaz.
/// </summary>
public sealed class DatabaseConnectionService : IDatabaseConnectionService
{
    private const string ProbeSql =
        "SELECT CONVERT(nvarchar(200), SERVERPROPERTY('ProductVersion')), DB_NAME(), " +
        "(SELECT COUNT(*) FROM sys.tables WHERE is_ms_shipped = 0);";

    private readonly IDatabaseConfigurationService _configuration;
    private readonly IDatabaseConnectionValidator _validator;

    public DatabaseConnectionService(
        IDatabaseConfigurationService configuration,
        IDatabaseConnectionValidator validator)
    {
        _configuration = configuration;
        _validator = validator;
    }

    public async Task<ConnectionTestResultDto> TestCurrentAsync(CancellationToken cancellationToken = default)
    {
        var request = await _configuration.GetCurrentRequestAsync(cancellationToken);
        return await TestAsync(request, cancellationToken);
    }

    public async Task<ConnectionTestResultDto> TestAsync(
        DatabaseConnectionRequest request,
        CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();

        var validation = _validator.Validate(request);
        if (!validation.IsValid)
            return Failure(string.Join(" ", validation.Errors), stopwatch);

        var connectionString = SqlConnectionStringFactory.Build(request, 10);

        try
        {
            await using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();
            command.CommandText = ProbeSql;
            command.CommandTimeout = 10;

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            string? version = null;
            string? databaseName = null;
            int? tableCount = null;

            if (await reader.ReadAsync(cancellationToken))
            {
                version = reader.GetString(0);
                databaseName = reader.GetString(1);
                tableCount = reader.GetInt32(2);
            }

            stopwatch.Stop();

            if (!string.Equals(databaseName, request.Database.Trim(), StringComparison.OrdinalIgnoreCase))
                return Failure($"La conexión se estableció, pero la base activa es '{databaseName}'.", stopwatch,
                    version, databaseName, tableCount);

            return new ConnectionTestResultDto
            {
                Success = true,
                Message = $"Conexión correcta. Base '{databaseName}' accesible; se reconocieron {tableCount} tablas.",
                ServerVersion = version,
                DatabaseName = databaseName,
                TableCount = tableCount,
                ElapsedMilliseconds = stopwatch.ElapsedMilliseconds
            };
        }
        catch (SqlException ex)
        {
            return Failure(FriendlySqlError(ex), stopwatch);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return Failure($"No se pudo completar la prueba de conexión ({ex.GetType().Name}).", stopwatch);
        }
    }

    private static string FriendlySqlError(SqlException ex) => ex.Number switch
    {
        18456 => "Autenticación fallida. Revise el usuario y la contraseña.",
        4060 or 911 => "No se pudo abrir la base de datos indicada. Revise su nombre y permisos.",
        -2 => "Tiempo de espera agotado. Revise el servidor, la instancia y el firewall.",
        53 or 10054 or 10061 => "No se pudo contactar el servidor SQL Server. Revise servidor e instancia.",
        _ => $"SQL Server devolvió el error {ex.Number}. Revise servidor, instancia y permisos."
    };

    private static ConnectionTestResultDto Failure(
        string message,
        Stopwatch stopwatch,
        string? version = null,
        string? databaseName = null,
        int? tableCount = null)
    {
        stopwatch.Stop();
        return new ConnectionTestResultDto
        {
            Success = false,
            Message = message,
            ServerVersion = version,
            DatabaseName = databaseName,
            TableCount = tableCount,
            ElapsedMilliseconds = stopwatch.ElapsedMilliseconds
        };
    }
}