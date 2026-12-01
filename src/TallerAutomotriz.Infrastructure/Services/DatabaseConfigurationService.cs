using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Options;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Infrastructure.Options;
using TallerAutomotriz.Infrastructure.Security;

namespace TallerAutomotriz.Infrastructure.Services;

/// <summary>
/// Guarda, restaura y entrega de forma centralizada la configuración de conexión.
/// La contraseña se cifra con ASP.NET Core Data Protection antes de escribirse en disco.
/// </summary>
public sealed class DatabaseConfigurationService : IDatabaseConfigurationService, IConnectionStringProvider
{
    private readonly TallerAutomotrizOptions _options;
    private readonly IDatabaseConnectionValidator _validator;
    private readonly ProtectedJsonStore<StoredDatabaseConnection> _store;
    private readonly ProtectedJsonStore<StoredDatabaseConnection> _previousStore;
    private readonly object _sync = new();

    private StoredDatabaseConnection? _current;
    private bool _usingDefault;
    private bool _initialized;

    public DatabaseConfigurationService(
        IOptions<TallerAutomotrizOptions> options,
        IDataProtectionProvider dataProtectionProvider,
        IDatabaseConnectionValidator validator,
        string contentRootPath)
    {
        _options = options.Value;
        _validator = validator;
        _store = new ProtectedJsonStore<StoredDatabaseConnection>(
            dataProtectionProvider,
            "TallerAutomotriz.DatabaseConnection.v1",
            _options.Resolve(_options.DatabaseSettingsFilePath, contentRootPath));
        _previousStore = new ProtectedJsonStore<StoredDatabaseConnection>(
            dataProtectionProvider,
            "TallerAutomotriz.DatabaseConnection.Previous.v1",
            _options.Resolve(_options.PreviousDatabaseSettingsFilePath, contentRootPath));
    }

    public Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            if (_initialized) return Task.CompletedTask;
            var saved = _store.Load();
            _current = saved ?? SqlConnectionStringFactory.ToStored(
                SqlConnectionStringFactory.Parse(_options.DefaultConnection));
            _usingDefault = saved is null;
            _initialized = true;
        }
        return Task.CompletedTask;
    }

    public string GetCurrentConnectionString()
    {
        lock (_sync)
        {
            EnsureInitialized();
            return SqlConnectionStringFactory.Build(SqlConnectionStringFactory.ToRequest(_current!), 15);
        }
    }

    public async Task<DatabaseConnectionRequest> GetCurrentRequestAsync(CancellationToken cancellationToken = default)
    {
        await InitializeAsync(cancellationToken);
        lock (_sync) return SqlConnectionStringFactory.ToRequest(_current!);
    }

    public async Task<DatabaseConnectionDto> GetAsync(CancellationToken cancellationToken = default)
    {
        await InitializeAsync(cancellationToken);
        lock (_sync)
        {
            EnsureInitialized();
            return SqlConnectionStringFactory.ToDto(_current!, _usingDefault, _previousStore.Exists());
        }
    }

    public async Task<DatabaseConnectionDto> SaveAsync(DatabaseConnectionRequest request, CancellationToken cancellationToken = default)
    {
        var validation = _validator.Validate(request);
        if (!validation.IsValid)
            throw new ArgumentException(string.Join(" ", validation.Errors));

        await InitializeAsync(cancellationToken);
        lock (_sync)
        {
            EnsureInitialized();
            if (_current is not null && !_usingDefault)
                _previousStore.Save(_current);

            var updated = SqlConnectionStringFactory.ToStored(request);
            _store.Save(updated);
            _current = updated;
            _usingDefault = false;
            return SqlConnectionStringFactory.ToDto(_current, false, true);
        }
    }

    public async Task<DatabaseConnectionDto?> RestorePreviousAsync(CancellationToken cancellationToken = default)
    {
        await InitializeAsync(cancellationToken);
        lock (_sync)
        {
            var previous = _previousStore.Load();
            if (previous is null) return null;

            _store.Save(previous);
            _current = previous;
            _usingDefault = false;
            _previousStore.Delete();
            return SqlConnectionStringFactory.ToDto(previous, false, false);
        }
    }

    private void EnsureInitialized()
    {
        if (_initialized || _current is not null) return;
        var saved = _store.Load();
        _current = saved ?? SqlConnectionStringFactory.ToStored(
            SqlConnectionStringFactory.Parse(_options.DefaultConnection));
        _usingDefault = saved is null;
        _initialized = true;
    }
}