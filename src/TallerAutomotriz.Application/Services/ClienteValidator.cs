using System.Text.RegularExpressions;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.Application.Services;

/// <summary>
/// Validaciones puras del módulo de clientes. Replican los CHECK existentes en la base de datos
/// sin acceder a ella, para poder probarlas de forma aislada.
/// </summary>
public static partial class ClienteValidator
{
    private static readonly string[] TiposPersona = { "fisica", "moral" };
    private static readonly string[] TiposContacto = { "telefono", "movil", "correo", "whatsapp" };
    private static readonly string[] TiposDireccion = { "fiscal", "particular", "entrega" };

    public static ValidationResult ValidateSave(ClienteSaveRequest request)
    {
        var result = ValidationResult.Ok();

        if (!TiposPersona.Contains(request.TipoPersona?.Trim().ToLowerInvariant() ?? string.Empty))
            result.AddError("TipoPersona debe ser 'fisica' o 'moral'.");

        if (string.IsNullOrWhiteSpace(request.NombreRazonSocial))
            result.AddError("NombreRazonSocial es obligatorio.");
        else if (request.NombreRazonSocial.Trim().Length > 150)
            result.AddError("NombreRazonSocial no puede superar 150 caracteres.");

        if (request.ApellidoPaterno?.Trim().Length > 50)
            result.AddError("ApellidoPaterno no puede superar 50 caracteres.");
        if (request.ApellidoMaterno?.Trim().Length > 50)
            result.AddError("ApellidoMaterno no puede superar 50 caracteres.");

        if (!string.IsNullOrWhiteSpace(request.Rfc))
        {
            var rfc = request.Rfc.Trim().ToUpperInvariant();
            if (rfc.Length is not (12 or 13) || !RfcPattern().IsMatch(rfc))
                result.AddError("Rfc debe tener 12 o 13 caracteres válidos.");
        }

        if (request.RegimenFiscal is { Length: > 3 })
            result.AddError("RegimenFiscal no puede superar 3 caracteres.");

        if (request.FechaNacimiento.HasValue && request.FechaNacimiento.Value > DateOnly.FromDateTime(DateTime.UtcNow))
            result.AddError("FechaNacimiento no puede ser futura.");

        if (request.LimiteCredito < 0)
            result.AddError("LimiteCredito no puede ser negativo.");

        if (request.AceptaAvisoPrivacidad && request.FechaAceptacionAviso is null)
            result.AddError("FechaAceptacionAviso es obligatoria cuando se acepta el aviso de privacidad.");

        return result;
    }

    public static ValidationResult ValidateContacto(ContactoClienteSaveRequest request)
    {
        var result = ValidationResult.Ok();

        if (!TiposContacto.Contains(request.TipoContacto?.Trim().ToLowerInvariant() ?? string.Empty))
            result.AddError("TipoContacto debe ser 'telefono', 'movil', 'correo' o 'whatsapp'.");

        if (string.IsNullOrWhiteSpace(request.ValorContacto))
            result.AddError("ValorContacto es obligatorio.");
        else if (request.ValorContacto.Trim().Length > 150)
            result.AddError("ValorContacto no puede superar 150 caracteres.");

        if (request.NombreContacto?.Trim().Length > 100)
            result.AddError("NombreContacto no puede superar 100 caracteres.");

        var tipo = request.TipoContacto?.Trim().ToLowerInvariant();
        if (tipo == "correo" && !string.IsNullOrWhiteSpace(request.ValorContacto) &&
            !EmailPattern().IsMatch(request.ValorContacto.Trim()))
        {
            result.AddError("ValorContacto debe ser un correo válido cuando TipoContacto es 'correo'.");
        }

        return result;
    }

    public static ValidationResult ValidateDireccion(DireccionClienteSaveRequest request)
    {
        var result = ValidationResult.Ok();

        if (!TiposDireccion.Contains(request.TipoDireccion?.Trim().ToLowerInvariant() ?? string.Empty))
            result.AddError("TipoDireccion debe ser 'fiscal', 'particular' o 'entrega'.");

        if (string.IsNullOrWhiteSpace(request.Calle)) result.AddError("Calle es obligatoria.");
        if (string.IsNullOrWhiteSpace(request.NumeroExterior)) result.AddError("NumeroExterior es obligatorio.");
        if (string.IsNullOrWhiteSpace(request.Colonia)) result.AddError("Colonia es obligatoria.");
        if (string.IsNullOrWhiteSpace(request.Municipio)) result.AddError("Municipio es obligatorio.");
        if (string.IsNullOrWhiteSpace(request.Estado)) result.AddError("Estado es obligatorio.");

        if (string.IsNullOrWhiteSpace(request.CodigoPostal) ||
            !CodigoPostalPattern().IsMatch(request.CodigoPostal.Trim()))
            result.AddError("CodigoPostal debe tener exactamente 5 dígitos.");

        if (request.Calle?.Trim().Length > 100) result.AddError("Calle no puede superar 100 caracteres.");
        if (request.Colonia?.Trim().Length > 80) result.AddError("Colonia no puede superar 80 caracteres.");
        if (request.Municipio?.Trim().Length > 80) result.AddError("Municipio no puede superar 80 caracteres.");
        if (request.Estado?.Trim().Length > 60) result.AddError("Estado no puede superar 60 caracteres.");

        return result;
    }

    [GeneratedRegex(@"^[A-ZÑ&0-9]{12,13}$", RegexOptions.IgnoreCase)]
    private static partial Regex RfcPattern();

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailPattern();

    [GeneratedRegex(@"^\d{5}$")]
    private static partial Regex CodigoPostalPattern();
}
