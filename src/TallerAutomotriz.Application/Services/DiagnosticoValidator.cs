using System.Text.RegularExpressions;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.Application.Services;

/// <summary>Validaciones puras de diagnósticos, pruebas y catálogo de fallas.</summary>
public static partial class DiagnosticoValidator
{
    private static readonly string[] Estatus = { "en_proceso", "concluido", "cancelado" };
    private static readonly string[] Sistemas =
    {
        "motor", "transmision", "frenos", "suspension", "direccion",
        "electrico", "climatizacion", "escape", "carroceria"
    };
    private static readonly string[] Severidades = { "leve", "moderada", "grave", "critica" };
    private static readonly string[] TiposObservacion =
        { "hallazgo", "recomendacion", "advertencia", "nota_interna" };

    [GeneratedRegex("^[A-Z0-9-]{1,20}$")]
    private static partial Regex CodigoRegex();

    public static ValidationResult ValidateDiagnostico(DiagnosticoSaveRequest request)
    {
        var result = ValidationResult.Ok();
        if (request.IdOrdenTrabajo <= 0) result.AddError("IdOrdenTrabajo es obligatorio.");
        if (request.IdEmpleadoTecnico <= 0) result.AddError("IdEmpleadoTecnico es obligatorio.");
        ValidateSintoma(request.SintomaConfirmado, result);
        return result;
    }

    public static ValidationResult ValidateDiagnosticoUpdate(DiagnosticoUpdateRequest request)
    {
        var result = ValidationResult.Ok();
        ValidateSintoma(request.SintomaConfirmado, result);
        if (request.Conclusion is { Length: > 4000 })
            result.AddError("Conclusion no puede superar 4000 caracteres.");
        return result;
    }

    public static ValidationResult ValidateDiagnosticoEstatus(DiagnosticoEstatusRequest request)
    {
        var result = ValidationResult.Ok();
        if (!Estatus.Contains(request.Estatus?.Trim().ToLowerInvariant() ?? string.Empty))
            result.AddError("Estatus debe ser 'en_proceso', 'concluido' o 'cancelado'.");
        if (request.Conclusion is { Length: > 4000 })
            result.AddError("Conclusion no puede superar 4000 caracteres.");
        return result;
    }

    public static ValidationResult ValidateFalla(DiagnosticoFallaSaveRequest request)
    {
        var result = ValidationResult.Ok();
        if (request.IdFalla <= 0) result.AddError("IdFalla es obligatorio.");
        if (request.PrioridadReparacion is < 1 or > 5)
            result.AddError("PrioridadReparacion debe estar entre 1 y 5.");
        if (request.CausaProbable is { Length: > 300 })
            result.AddError("CausaProbable no puede superar 300 caracteres.");
        return result;
    }

    public static ValidationResult ValidateResultado(ResultadoPruebaSaveRequest request)
    {
        var result = ValidationResult.Ok();
        if (request.IdPruebaDiagnostico <= 0)
            result.AddError("IdPruebaDiagnostico es obligatorio.");
        if (string.IsNullOrWhiteSpace(request.ParametroMedido))
            result.AddError("ParametroMedido es obligatorio.");
        else if (request.ParametroMedido.Trim().Length > 60)
            result.AddError("ParametroMedido no puede superar 60 caracteres.");
        if (request.RangoMinimo.HasValue && request.RangoMaximo.HasValue &&
            request.RangoMinimo > request.RangoMaximo)
            result.AddError("RangoMinimo no puede ser mayor que RangoMaximo.");
        if (request.ValorMedido.HasValue && request.RangoMinimo.HasValue && request.RangoMaximo.HasValue)
        {
            var dentro = request.ValorMedido >= request.RangoMinimo && request.ValorMedido <= request.RangoMaximo;
            if (request.DentroDeRango.HasValue && request.DentroDeRango != dentro)
                result.AddError("DentroDeRango no coincide con los rangos capturados.");
        }
        if (request.Observacion is { Length: > 250 })
            result.AddError("Observacion no puede superar 250 caracteres.");
        return result;
    }

    public static ValidationResult ValidateObservacion(ObservacionDiagnosticoSaveRequest request)
    {
        var result = ValidationResult.Ok();
        if (request.IdEmpleado <= 0) result.AddError("IdEmpleado es obligatorio.");
        if (!TiposObservacion.Contains(request.TipoObservacion?.Trim().ToLowerInvariant() ?? string.Empty))
            result.AddError("TipoObservacion debe ser 'hallazgo', 'recomendacion', 'advertencia' o 'nota_interna'.");
        if (string.IsNullOrWhiteSpace(request.Texto))
            result.AddError("Texto es obligatorio.");
        return result;
    }

    public static ValidationResult ValidateCatalogoFalla(CatalogoFallaSaveRequest request)
    {
        var result = ValidationResult.Ok();
        var codigo = request.CodigoFalla?.Trim().ToUpperInvariant() ?? string.Empty;
        if (!CodigoRegex().IsMatch(codigo))
            result.AddError("CodigoFalla debe tener de 1 a 20 caracteres alfanuméricos o guiones.");

        if (string.IsNullOrWhiteSpace(request.NombreFalla))
            result.AddError("NombreFalla es obligatorio.");
        else if (request.NombreFalla.Trim().Length > 120)
            result.AddError("NombreFalla no puede superar 120 caracteres.");

        if (!Sistemas.Contains(request.SistemaAfectado?.Trim().ToLowerInvariant() ?? string.Empty))
            result.AddError("SistemaAfectado no es un valor permitido.");

        if (!Severidades.Contains(request.Severidad?.Trim().ToLowerInvariant() ?? string.Empty))
            result.AddError("Severidad debe ser 'leve', 'moderada', 'grave' o 'critica'.");

        if (request.Descripcion is { Length: > 300 })
            result.AddError("Descripcion no puede superar 300 caracteres.");
        return result;
    }

    public static ValidationResult ValidatePrueba(PruebaDiagnosticoSaveRequest request)
    {
        var result = ValidationResult.Ok();
        var codigo = request.CodigoPrueba?.Trim().ToUpperInvariant() ?? string.Empty;
        if (!CodigoRegex().IsMatch(codigo))
            result.AddError("CodigoPrueba debe tener de 1 a 20 caracteres alfanuméricos o guiones.");

        if (string.IsNullOrWhiteSpace(request.NombrePrueba))
            result.AddError("NombrePrueba es obligatorio.");
        else if (request.NombrePrueba.Trim().Length > 100)
            result.AddError("NombrePrueba no puede superar 100 caracteres.");

        if (string.IsNullOrWhiteSpace(request.SistemaVehicular))
            result.AddError("SistemaVehicular es obligatorio.");
        else if (request.SistemaVehicular.Trim().Length > 20)
            result.AddError("SistemaVehicular no puede superar 20 caracteres.");

        if (request.EquipoRequerido is { Length: > 80 })
            result.AddError("EquipoRequerido no puede superar 80 caracteres.");
        if (request.DuracionEstimadaMin <= 0)
            result.AddError("DuracionEstimadaMin debe ser mayor que cero.");
        return result;
    }

    private static void ValidateSintoma(string sintoma, ValidationResult result)
    {
        if (string.IsNullOrWhiteSpace(sintoma))
            result.AddError("SintomaConfirmado es obligatorio.");
        else if (sintoma.Trim().Length > 500)
            result.AddError("SintomaConfirmado no puede superar 500 caracteres.");
    }
}
