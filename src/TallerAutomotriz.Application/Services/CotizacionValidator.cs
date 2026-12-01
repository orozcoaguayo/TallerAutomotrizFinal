using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.Application.Services;

/// <summary>Validaciones puras de cotizaciones, versiones, conceptos y autorizaciones.</summary>
public static class CotizacionValidator
{
    private static readonly string[] Estatus =
        { "borrador", "enviada", "aceptada", "rechazada", "vencida", "cancelada" };

    private static readonly string[] Decisiones = { "aprobada", "rechazada", "parcial" };
    private static readonly string[] Medios = { "presencial", "telefono", "whatsapp", "correo", "firma_digital" };

    public static ValidationResult ValidateCotizacion(CotizacionSaveRequest request)
    {
        var result = ValidationResult.Ok();
        if (request.IdOrdenTrabajo <= 0) result.AddError("IdOrdenTrabajo es obligatorio.");
        if (request.IdEmpleadoElabora <= 0) result.AddError("IdEmpleadoElabora es obligatorio.");
        if (request.Notas is { Length: > 500 })
            result.AddError("Notas no puede superar 500 caracteres.");
        return result;
    }

    public static ValidationResult ValidateEstatus(CotizacionEstatusRequest request)
    {
        var result = ValidationResult.Ok();
        if (!Estatus.Contains(request.Estatus?.Trim().ToLowerInvariant() ?? string.Empty))
            result.AddError("Estatus debe ser 'borrador', 'enviada', 'aceptada', 'rechazada', 'vencida' o 'cancelada'.");
        return result;
    }

    public static ValidationResult ValidateVersion(VersionCotizacionSaveRequest request)
    {
        var result = ValidationResult.Ok();
        if (request.MotivoVersion is { Length: > 200 })
            result.AddError("MotivoVersion no puede superar 200 caracteres.");

        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);
        if (request.FechaVigencia == default)
            result.AddError("FechaVigencia es obligatoria.");
        else if (request.FechaVigencia < hoy)
            result.AddError("FechaVigencia no puede estar en el pasado.");

        if (request.Detalles is null || request.Detalles.Count == 0)
            result.AddError("La versión debe incluir al menos un concepto.");
        else
        {
            for (var i = 0; i < request.Detalles.Count; i++)
            {
                var detalle = request.Detalles[i];
                var prefijo = $"Detalle {i + 1}: ";
                if (detalle is null)
                {
                    result.AddError(prefijo + "no puede ser nulo.");
                    continue;
                }

                if (detalle.IdServicio is null && detalle.IdRefaccion is null &&
                    string.IsNullOrWhiteSpace(detalle.DescripcionConcepto))
                    result.AddError(prefijo + "requiere servicio, refacción o descripción.");
                if (detalle.IdImpuesto <= 0)
                    result.AddError(prefijo + "IdImpuesto es obligatorio.");
                if (detalle.Cantidad <= 0)
                    result.AddError(prefijo + "Cantidad debe ser mayor que cero.");
                if (detalle.PrecioUnitario < 0)
                    result.AddError(prefijo + "PrecioUnitario no puede ser negativo.");
                if (detalle.DescuentoPct is < 0 or > 100)
                    result.AddError(prefijo + "DescuentoPct debe estar entre 0 y 100.");
                if (detalle.DescripcionConcepto is { Length: > 200 })
                    result.AddError(prefijo + "DescripcionConcepto no puede superar 200 caracteres.");
            }
        }

        return result;
    }

    public static ValidationResult ValidateAutorizacion(AutorizacionCotizacionSaveRequest request)
    {
        var result = ValidationResult.Ok();
        if (!Decisiones.Contains(request.Decision?.Trim().ToLowerInvariant() ?? string.Empty))
            result.AddError("Decision debe ser 'aprobada', 'rechazada' o 'parcial'.");

        if (string.IsNullOrWhiteSpace(request.NombreQuienAutoriza))
            result.AddError("NombreQuienAutoriza es obligatorio.");
        else if (request.NombreQuienAutoriza.Trim().Length > 100)
            result.AddError("NombreQuienAutoriza no puede superar 100 caracteres.");

        if (!Medios.Contains(request.Medio?.Trim().ToLowerInvariant() ?? string.Empty))
            result.AddError("Medio debe ser 'presencial', 'telefono', 'whatsapp', 'correo' o 'firma_digital'.");

        if (request.AlcanceAprobado is { Length: > 300 })
            result.AddError("AlcanceAprobado no puede superar 300 caracteres.");
        if (request.Comentario is { Length: > 300 })
            result.AddError("Comentario no puede superar 300 caracteres.");
        return result;
    }

    /// <summary>Transiciones permitidas para no reabrir cotizaciones cerradas.</summary>
    public static bool EsTransicionPermitida(string actual, string nuevo) => (actual, nuevo) switch
    {
        ("borrador", "enviada") => true,
        ("borrador", "cancelada") => true,
        ("enviada", "aceptada") => true,
        ("enviada", "rechazada") => true,
        ("enviada", "vencida") => true,
        ("enviada", "cancelada") => true,
        _ => actual == nuevo
    };
}
