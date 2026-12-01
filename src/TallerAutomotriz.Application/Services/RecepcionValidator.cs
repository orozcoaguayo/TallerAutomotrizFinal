using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.Application.Services;

/// <summary>Validaciones puras de recepciones. Replica los CHECK de <c>recepciones</c>.</summary>
public static class RecepcionValidator
{
    private static readonly string[] NivelesCombustible = { "vacio", "1/4", "1/2", "3/4", "lleno" };

    public static ValidationResult ValidateSave(RecepcionSaveRequest request)
    {
        var result = ValidationResult.Ok();

        if (request.IdCliente <= 0)
            result.AddError("IdCliente es obligatorio.");

        if (request.IdVehiculo <= 0)
            result.AddError("IdVehiculo es obligatorio.");

        if (request.IdEmpleadoRecepciona <= 0)
            result.AddError("IdEmpleadoRecepciona es obligatorio.");

        if (request.IdCita is < 0)
            result.AddError("IdCita no puede ser negativo.");

        if (!NivelesCombustible.Contains(request.NivelCombustible?.Trim().ToLowerInvariant() ?? string.Empty))
            result.AddError("NivelCombustible debe ser 'vacio', '1/4', '1/2', '3/4' o 'lleno'.");

        if (string.IsNullOrWhiteSpace(request.MotivoIngreso))
            result.AddError("MotivoIngreso es obligatorio.");
        else if (request.MotivoIngreso.Trim().Length > 300)
            result.AddError("MotivoIngreso no puede superar 300 caracteres.");

        if (request.ObjetosPersonales is { Length: > 300 })
            result.AddError("ObjetosPersonales no puede superar 300 caracteres.");

        if (request.Kilometraje is < 0)
            result.AddError("Kilometraje no puede ser negativo.");

        if (request.FechaKilometraje.HasValue && request.FechaKilometraje.Value > DateTime.UtcNow)
            result.AddError("FechaKilometraje no puede ser futura.");

        return result;
    }
}
