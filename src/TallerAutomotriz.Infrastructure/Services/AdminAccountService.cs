using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Options;
using TallerAutomotriz.Application.Enums;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Infrastructure.Options;
using TallerAutomotriz.Infrastructure.Security;

namespace TallerAutomotriz.Infrastructure.Services;

/// <summary>
/// Cuenta administradora inicial. Se crea una sola vez con un token de configuración
/// suministrado por variable de entorno; el hash PBKDF2 se guarda protegido.
/// </summary>
public sealed class AdminAccountService : IAdminAccountService
{
    private const int Iterations = 600_000;
    private const int SaltSize = 16;
    private const int HashSize = 32;

    private sealed class AdminRecord
    {
        public string Username { get; set; } = string.Empty;
        public string Salt { get; set; } = string.Empty;
        public string Hash { get; set; } = string.Empty;
        public int Iterations { get; set; } = 100_000;
        public DateTimeOffset CreatedAtUtc { get; set; }
    }

    private readonly ProtectedJsonStore<AdminRecord> _store;
    private readonly string _setupToken;
    private AdminRecord? _record;
    private bool _initialized;
    private readonly object _sync = new();

    public AdminAccountService(
        IOptions<TallerAutomotrizOptions> options,
        IDataProtectionProvider dataProtectionProvider,
        string contentRootPath)
    {
        var settings = options.Value;
        _setupToken = settings.SetupToken;
        _store = new ProtectedJsonStore<AdminRecord>(
            dataProtectionProvider,
            "TallerAutomotriz.AdminAccount.v1",
            settings.Resolve(settings.AdminFilePath, contentRootPath));
    }

    public Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            if (_initialized) return Task.CompletedTask;
            _record = _store.Load();
            _initialized = true;
        }
        return Task.CompletedTask;
    }

    public async Task<bool> ExistsAsync(CancellationToken cancellationToken = default)
    {
        await InitializeAsync(cancellationToken);
        lock (_sync) return _record is not null;
    }

    public async Task<AdminCreationResult> CreateAsync(
        string setupToken,
        string username,
        string password,
        CancellationToken cancellationToken = default)
    {
        await InitializeAsync(cancellationToken);

        if (string.IsNullOrWhiteSpace(_setupToken) ||
            !CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(setupToken ?? string.Empty),
                Encoding.UTF8.GetBytes(_setupToken)))
            return AdminCreationResult.InvalidSetupToken;

        if (string.IsNullOrWhiteSpace(username) || username.Trim().Length > 100 ||
            string.IsNullOrWhiteSpace(password) || password.Length < 8)
            return AdminCreationResult.InvalidInput;

        lock (_sync)
        {
            if (_record is not null) return AdminCreationResult.AlreadyExists;

            var salt = RandomNumberGenerator.GetBytes(SaltSize);
            var hash = Rfc2898DeriveBytes.Pbkdf2(
                password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);

            var record = new AdminRecord
            {
                Username = username.Trim(),
                Salt = Convert.ToBase64String(salt),
                Hash = Convert.ToBase64String(hash),
                Iterations = Iterations,
                CreatedAtUtc = DateTimeOffset.UtcNow
            };

            _store.Save(record);
            _record = record;
            return AdminCreationResult.Created;
        }
    }

    public async Task<bool> ValidateCredentialsAsync(
        string username,
        string password,
        CancellationToken cancellationToken = default)
    {
        await InitializeAsync(cancellationToken);
        AdminRecord? record;
        lock (_sync) record = _record;
        if (record is null) return false;
        if (!string.Equals(record.Username, username?.Trim(), StringComparison.OrdinalIgnoreCase)) return false;

        var salt = Convert.FromBase64String(record.Salt);
        var expected = Convert.FromBase64String(record.Hash);
        var iterations = record.Iterations > 0 ? record.Iterations : 100_000;
        var actual = Rfc2898DeriveBytes.Pbkdf2(
            password ?? string.Empty, salt, iterations, HashAlgorithmName.SHA256, HashSize);
        return CryptographicOperations.FixedTimeEquals(expected, actual);
    }
}