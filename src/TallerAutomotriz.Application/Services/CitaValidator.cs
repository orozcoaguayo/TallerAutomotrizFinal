using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.Application.Services;

/// <summary>Validaciones puras de citas. Replica los CHECK de <c>citas</c>.</summary>
public static class CitaValidator
{
    private static readonly string[] Canales = { "telefono", "presencial", "web", "whatsapp" };
    private static readonly string[] Estatuses =
        { "programada", "confirmada", "cancelada", "atendida", "no_asistio" };

    public static ValidationResult ValidateSave(CitaSaveRequest request)
    {
        var result = ValidationResult.Ok();

        if (request.IdCliente <= 0)
            result.AddError("IdCliente es obligatorio.");

        if (request.IdVehiculo <= 0)
            result.AddError("IdVehiculo es obligatorio.");

        if (request.FechaHoraProgramada == default)
            result.AddError("FechaHoraProgramada es obligatoria.");
        else if (request.FechaHoraProgramada < DateTime.UtcNow.AddMinutes(-5))
            result.AddError("FechaHoraProgramada no puede estar en el pasado.");

        if (request.DuracionEstimadaMin <= 0)
            result.AddError("DuracionEstimadaMin debe ser mayor que cero.");
        else if (request.DuracionEstimadaMin > 480)
            result.AddError("DuracionEstimadaMin no puede superar 480 minutos.");

        if (!Canales.Contains(request.Canal?.Trim().ToLowerInvariant() ?? string.Empty))
            result.AddError("Canal debe ser 'telefono', 'presencial', 'web' o 'whatsapp'.");

        if (string.IsNullOrWhiteSpace(request.MotivoVisita))
            result.AddError("MotivoVisita es obligatorio.");
        else if (request.MotivoVisita.Trim().Length > 250)
            result.AddError("MotivoVisita no puede superar 250 caracteres.");

        var servicios = request.IdServicios?.Where(x => x > 0).ToList() ?? new List<int>();
        if (servicios.Count != servicios.Distinct().Count())
            result.AddError("IdServicios no puede contener duplicados.");

        return result;
    }

    public static ValidationResult ValidateCambioEstatus(CitaCambioEstatusRequest request)
    {
        var result = ValidationResult.Ok();
        var estatus = request.Estatus?.Trim().ToLowerInvariant() ?? string.Empty;

        if (!Estatuses.Contains(estatus))
            result.AddError("Estatus debe ser 'programada', 'confirmada', 'cancelada', 'atendida' o 'no_asistio'.");

        if (estatus == "cancelada" && string.IsNullOrWhiteSpace(request.MotivoCancelacion))
            result.AddError("MotivoCancelacion es obligatorio al cancelar.");

        if (request.MotivoCancelacion is { Length: > 200 })
            result.AddError("MotivoCancelacion no puede superar 200 caracteres.");

        return result;
    }
}
