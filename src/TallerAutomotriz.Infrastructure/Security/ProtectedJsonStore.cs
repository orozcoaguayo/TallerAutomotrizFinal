using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;

namespace TallerAutomotriz.Infrastructure.Security;

/// <summary>
/// Almacena un objeto JSON protegido mediante ASP.NET Core Data Protection.
/// </summary>
public sealed class ProtectedJsonStore<T> where T : class, new()
{
    private readonly IDataProtector _protector;
    private readonly string _path;

    public ProtectedJsonStore(IDataProtectionProvider provider, string purpose, string path)
    {
        _protector = provider.CreateProtector(purpose);
        _path = path;
    }

    public string Path => _path;

    public bool Exists() => File.Exists(_path);

    public T? Load()
    {
        if (!File.Exists(_path)) return null;
        try
        {
            var protectedBase64 = File.ReadAllText(_path);
            var protectedBytes = Convert.FromBase64String(protectedBase64);
            var plain = _protector.Unprotect(protectedBytes);
            return JsonSerializer.Deserialize<T>(plain);
        }
        catch (CryptographicException) { return null; }
        catch (FormatException) { return null; }
        catch (JsonException) { return null; }
    }

    public void Save(T value)
    {
        var directory = System.IO.Path.GetDirectoryName(_path);
        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
        var json = JsonSerializer.SerializeToUtf8Bytes(value);
        var protectedBytes = _protector.Protect(json);
        File.WriteAllText(_path, Convert.ToBase64String(protectedBytes));
    }

    public void Delete()
    {
        if (File.Exists(_path)) File.Delete(_path);
    }
}