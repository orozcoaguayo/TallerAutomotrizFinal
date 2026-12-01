using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Enums;
using TallerAutomotriz.Application.Interfaces;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.Application.Services;

/// <summary>
/// Validación pura de parámetros. No construye cadenas de conexión ni ejecuta SQL.
/// </summary>
public sealed class DatabaseConnectionValidator : IDatabaseConnectionValidator
{
    private const int MaxLength = 200;

    public ValidationResult Validate(DatabaseConnectionRequest request)
    {
        var result = ValidationResult.Ok();
        if (request is null)
        {
            result.AddError("No se recibieron datos de conexión.");
            return result;
        }

        if (string.IsNullOrWhiteSpace(request.Server))
            result.AddError("El servidor SQL Server es obligatorio.");
        else if (!IsSafeToken(request.Server))
            result.AddError("El servidor contiene caracteres no permitidos.");

        if (!string.IsNullOrWhiteSpace(request.Instance) && !IsSafeToken(request.Instance))
            result.AddError("La instancia contiene caracteres no permitidos.");

        if (string.IsNullOrWhiteSpace(request.Database))
            result.AddError("El nombre de la base de datos es obligatorio.");
        else if (!IsSafeToken(request.Database))
            result.AddError("La base de datos contiene caracteres no permitidos.");

        if (request.AuthenticationType == DatabaseAuthenticationType.SqlServer)
        {
            if (string.IsNullOrWhiteSpace(request.Username))
                result.AddError("El usuario SQL Server es obligatorio con autenticación SQL.");
            if (string.IsNullOrWhiteSpace(request.Password))
                result.AddError("La contraseña es obligatoria con autenticación SQL.");
        }

        if (request.Username is { Length: > MaxLength })
            result.AddError("El usuario es demasiado largo.");

        return result;
    }

    private static bool IsSafeToken(string value)
    {
        if (value.Trim().Length == 0 || value.Trim().Length > MaxLength)
            return false;
        return !value.Contains(';') && !value.Contains('\r') && !value.Contains('\n') && !value.Contains('=');
    }
}