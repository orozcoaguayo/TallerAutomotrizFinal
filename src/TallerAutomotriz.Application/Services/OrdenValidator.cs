using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.Application.Services;

/// <summary>Validaciones puras de órdenes, asignaciones y cambios de estado.</summary>
public static class OrdenValidator
{
    private static readonly string[] TiposOrden = { "correctivo", "preventivo", "garantia", "siniestro" };
    private static readonly string[] Prioridades = { "baja", "normal", "alta", "urgente" };
    private static readonly string[] RolesAsignacion =
        { "asesor", "tecnico_lider", "tecnico_apoyo", "calidad" };

    public static ValidationResult ValidateCreacion(OrdenCreacionRequest request)
    {
        var result = ValidationResult.Ok();

        if (request.IdRecepcion <= 0)
            result.AddError("IdRecepcion es obligatorio.");

        if (request.IdEmpleadoAsesor <= 0)
            result.AddError("IdEmpleadoAsesor es obligatorio.");

        if (request.IdUsuario <= 0)
            result.AddError("IdUsuario es obligatorio; el historial exige un usuario de la BD.");

        if (!TiposOrden.Contains(request.TipoOrden?.Trim().ToLowerInvariant() ?? string.Empty))
            result.AddError("TipoOrden debe ser 'correctivo', 'preventivo', 'garantia' o 'siniestro'.");

        var prioridad = request.Prioridad?.Trim().ToLowerInvariant() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(prioridad)) prioridad = "normal";
        if (!Prioridades.Contains(prioridad))
            result.AddError("Prioridad debe ser 'baja', 'normal', 'alta' o 'urgente'.");

        if (request.FechaPromesaEntrega.HasValue &&
            request.FechaPromesaEntrega.Value < DateTime.UtcNow.AddMinutes(-5))
            result.AddError("FechaPromesaEntrega no puede estar en el pasado.");

        if (request.Comentario is { Length: > 250 })
            result.AddError("Comentario no puede superar 250 caracteres.");

        return result;
    }

    public static ValidationResult ValidateCambioEstado(OrdenCambioEstadoRequest request)
    {
        var result = ValidationResult.Ok();

        if (request.IdEstadoOrden <= 0)
            result.AddError("IdEstadoOrden es obligatorio.");

        if (request.IdUsuario <= 0)
            result.AddError("IdUsuario es obligatorio; el historial exige un usuario de la BD.");

        if (request.Comentario is { Length: > 250 })
            result.AddError("Comentario no puede superar 250 caracteres.");

        return result;
    }

    public static ValidationResult ValidateAsignacion(AsignacionOrdenSaveRequest request)
    {
        var result = ValidationResult.Ok();

        if (request.IdEmpleado <= 0)
            result.AddError("IdEmpleado es obligatorio.");

        if (!RolesAsignacion.Contains(request.RolAsignacion?.Trim().ToLowerInvariant() ?? string.Empty))
            result.AddError("RolAsignacion debe ser 'asesor', 'tecnico_lider', 'tecnico_apoyo' o 'calidad'.");

        return result;
    }
}
