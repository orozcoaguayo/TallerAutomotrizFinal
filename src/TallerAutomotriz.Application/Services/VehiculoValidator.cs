using System.Text.RegularExpressions;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.Application.Services;

/// <summary>
/// Validaciones puras del módulo de vehículos. Replican los CHECK existentes en la base de datos.
/// </summary>
public static partial class VehiculoValidator
{
    private static readonly string[] MotivosCambio = { "alta_inicial", "compra", "venta", "herencia", "donacion" };
    private static readonly string[] FuentesKm = { "recepcion", "cita", "mantenimiento", "manual" };
    private static readonly string[] TiposDocumento =
    {
        "tarjeta_circulacion", "poliza_seguro", "factura_origen", "verificacion", "otro"
    };

    public static ValidationResult ValidateSave(VehiculoSaveRequest request)
    {
        var result = ValidationResult.Ok();

        if (request.IdModelo <= 0)
            result.AddError("IdModelo es obligatorio.");

        if (string.IsNullOrWhiteSpace(request.Vin))
        {
            result.AddError("Vin es obligatorio.");
        }
        else
        {
            var vin = request.Vin.Trim().ToUpperInvariant();
            if (vin.Length != 17)
                result.AddError("Vin debe tener exactamente 17 caracteres.");
            if (VinPattern().IsMatch(vin))
                result.AddError("Vin no puede contener las letras I, O ni Q.");
        }

        if (request.Placas is { Length: > 10 })
            result.AddError("Placas no puede superar 10 caracteres.");

        if (request.AnioModelo < 1950)
            result.AddError("AnioModelo debe ser mayor o igual que 1950.");

        if (string.IsNullOrWhiteSpace(request.Color))
            result.AddError("Color es obligatorio.");
        else if (request.Color.Trim().Length > 30)
            result.AddError("Color no puede superar 30 caracteres.");

        if (request.NumeroMotor is { Length: > 25 })
            result.AddError("NumeroMotor no puede superar 25 caracteres.");

        return result;
    }

    public static ValidationResult ValidateCambioPropietario(CambioPropietarioRequest request)
    {
        var result = ValidationResult.Ok();

        if (request.IdCliente <= 0)
            result.AddError("IdCliente es obligatorio.");

        if (request.FechaInicio == default)
            result.AddError("FechaInicio es obligatoria.");
        else if (request.FechaInicio > DateOnly.FromDateTime(DateTime.UtcNow))
            result.AddError("FechaInicio no puede ser futura.");

        if (!MotivosCambio.Contains(request.MotivoCambio?.Trim().ToLowerInvariant() ?? string.Empty))
            result.AddError("MotivoCambio debe ser 'alta_inicial', 'compra', 'venta', 'herencia' o 'donacion'.");

        if (request.DocumentoAcreditacion is { Length: > 60 })
            result.AddError("DocumentoAcreditacion no puede superar 60 caracteres.");

        return result;
    }

    public static ValidationResult ValidateKilometraje(KilometrajeSaveRequest request)
    {
        var result = ValidationResult.Ok();

        if (request.Kilometraje < 0)
            result.AddError("Kilometraje no puede ser negativo.");

        if (request.FechaLectura == default)
            result.AddError("FechaLectura es obligatoria.");
        else if (request.FechaLectura > DateTime.UtcNow)
            result.AddError("FechaLectura no puede ser futura.");

        if (!FuentesKm.Contains(request.Fuente?.Trim().ToLowerInvariant() ?? string.Empty))
            result.AddError("Fuente debe ser 'recepcion', 'cita', 'mantenimiento' o 'manual'.");

        return result;
    }

    public static ValidationResult ValidateDocumento(DocumentoVehiculoSaveRequest request)
    {
        var result = ValidationResult.Ok();

        if (request.IdUsuarioRegistro <= 0)
            result.AddError("IdUsuarioRegistro es obligatorio.");

        if (!TiposDocumento.Contains(request.TipoDocumento?.Trim().ToLowerInvariant() ?? string.Empty))
            result.AddError("TipoDocumento debe ser 'tarjeta_circulacion', 'poliza_seguro', 'factura_origen', 'verificacion' u 'otro'.");

        if (request.NumeroDocumento is { Length: > 40 })
            result.AddError("NumeroDocumento no puede superar 40 caracteres.");

        if (string.IsNullOrWhiteSpace(request.ArchivoUrl))
            result.AddError("ArchivoUrl es obligatorio.");
        else if (request.ArchivoUrl.Trim().Length > 300)
            result.AddError("ArchivoUrl no puede superar 300 caracteres.");

        if (request.FechaEmision.HasValue && request.FechaVencimiento.HasValue &&
            request.FechaVencimiento.Value < request.FechaEmision.Value)
            result.AddError("FechaVencimiento no puede ser anterior a FechaEmision.");

        return result;
    }

    [GeneratedRegex(@"[IOQ]")]
    private static partial Regex VinPattern();
}
