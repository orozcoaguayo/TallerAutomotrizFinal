using System.Text.RegularExpressions;
using TallerAutomotriz.Application.DTOs;
using TallerAutomotriz.Application.Models;

namespace TallerAutomotriz.Application.Services;

/// <summary>Validaciones puras de empleados y RR. HH. Replican los CHECK de la base.</summary>
public static partial class EmpleadoValidator
{
    private static readonly string[] Estatus = { "activo", "baja", "licencia" };
    private static readonly string[] Areas =
        { "Recepción", "Taller", "Almacén", "Caja", "Administración", "Compras" };
    private static readonly string[] Niveles = { "basico", "intermedio", "avanzado", "experto" };
    private static readonly string[] EstatusAsistencia =
        { "presente", "retardo", "falta", "justificada", "descanso" };
    private static readonly string[] TiposAusencia = { "vacaciones", "permiso", "incapacidad" };
    private static readonly string[] EstatusVacacion =
        { "solicitada", "aprobada", "rechazada", "cancelada" };

    [GeneratedRegex("^[A-Z0-9]{18}$")]
    private static partial Regex CurpRegex();

    [GeneratedRegex("^[A-Z0-9]{13}$")]
    private static partial Regex RfcRegex();

    [GeneratedRegex("^[0-9]{11}$")]
    private static partial Regex NssRegex();

    public static ValidationResult ValidateEmpleado(EmpleadoSaveRequest request)
    {
        var result = ValidationResult.Ok();

        if (request.IdPuesto <= 0) result.AddError("IdPuesto es obligatorio.");
        if (request.IdEmpleadoJefe is <= 0) result.AddError("IdEmpleadoJefe no puede ser negativo.");

        if (string.IsNullOrWhiteSpace(request.NumeroEmpleado))
            result.AddError("NumeroEmpleado es obligatorio.");
        else if (request.NumeroEmpleado.Trim().Length > 15)
            result.AddError("NumeroEmpleado no puede superar 15 caracteres.");

        if (string.IsNullOrWhiteSpace(request.Nombre))
            result.AddError("Nombre es obligatorio.");
        else if (request.Nombre.Trim().Length > 60)
            result.AddError("Nombre no puede superar 60 caracteres.");

        if (string.IsNullOrWhiteSpace(request.ApellidoPaterno))
            result.AddError("ApellidoPaterno es obligatorio.");
        else if (request.ApellidoPaterno.Trim().Length > 50)
            result.AddError("ApellidoPaterno no puede superar 50 caracteres.");

        if (request.ApellidoMaterno is { Length: > 50 })
            result.AddError("ApellidoMaterno no puede superar 50 caracteres.");

        var curp = request.Curp?.Trim().ToUpperInvariant() ?? string.Empty;
        if (!CurpRegex().IsMatch(curp)) result.AddError("CURP debe tener 18 caracteres alfanuméricos.");

        var rfc = request.Rfc?.Trim().ToUpperInvariant() ?? string.Empty;
        if (!RfcRegex().IsMatch(rfc)) result.AddError("RFC debe tener 13 caracteres alfanuméricos.");

        var nss = request.Nss?.Trim() ?? string.Empty;
        if (!NssRegex().IsMatch(nss)) result.AddError("NSS debe tener 11 dígitos.");

        if (request.FechaNacimiento == default)
            result.AddError("FechaNacimiento es obligatoria.");
        else if (request.FechaNacimiento > DateOnly.FromDateTime(DateTime.UtcNow))
            result.AddError("FechaNacimiento no puede ser futura.");

        if (request.FechaIngreso == default)
            result.AddError("FechaIngreso es obligatoria.");
        else if (request.FechaNacimiento != default && request.FechaIngreso <= request.FechaNacimiento)
            result.AddError("FechaIngreso debe ser posterior a FechaNacimiento.");

        if (request.SalarioDiario <= 0)
            result.AddError("SalarioDiario debe ser mayor que cero.");

        if (request.CorreoInstitucional is { Length: > 150 })
            result.AddError("CorreoInstitucional no puede superar 150 caracteres.");
        else if (!string.IsNullOrWhiteSpace(request.CorreoInstitucional) &&
                 !request.CorreoInstitucional.Contains('@'))
            result.AddError("CorreoInstitucional no tiene un formato válido.");

        if (request.TelefonoMovil is { Length: > 15 })
            result.AddError("TelefonoMovil no puede superar 15 caracteres.");

        if (!Estatus.Contains(request.Estatus?.Trim().ToLowerInvariant() ?? string.Empty))
            result.AddError("Estatus debe ser 'activo', 'baja' o 'licencia'.");

        return result;
    }

    public static ValidationResult ValidateEstatus(EmpleadoEstatusRequest request)
    {
        var result = ValidationResult.Ok();
        var estatus = request.Estatus?.Trim().ToLowerInvariant() ?? string.Empty;
        if (!Estatus.Contains(estatus))
            result.AddError("Estatus debe ser 'activo', 'baja' o 'licencia'.");
        if (estatus == "baja" && request.FechaBaja is null)
            result.AddError("FechaBaja es obligatoria cuando el estatus es 'baja'.");
        return result;
    }

    public static ValidationResult ValidatePuesto(PuestoSaveRequest request)
    {
        var result = ValidationResult.Ok();
        if (string.IsNullOrWhiteSpace(request.NombrePuesto))
            result.AddError("NombrePuesto es obligatorio.");
        else if (request.NombrePuesto.Trim().Length > 60)
            result.AddError("NombrePuesto no puede superar 60 caracteres.");

        if (!Areas.Contains(request.Area?.Trim() ?? string.Empty))
            result.AddError("Area debe ser Recepción, Taller, Almacén, Caja, Administración o Compras.");

        if (request.SalarioDiarioMinimo < 0 || request.SalarioDiarioMaximo < 0)
            result.AddError("Los salarios no pueden ser negativos.");
        if (request.SalarioDiarioMaximo < request.SalarioDiarioMinimo)
            result.AddError("SalarioDiarioMaximo debe ser mayor o igual al mínimo.");
        return result;
    }

    public static ValidationResult ValidateEspecialidad(EspecialidadSaveRequest request)
    {
        var result = ValidationResult.Ok();
        if (string.IsNullOrWhiteSpace(request.NombreEspecialidad))
            result.AddError("NombreEspecialidad es obligatorio.");
        else if (request.NombreEspecialidad.Trim().Length > 60)
            result.AddError("NombreEspecialidad no puede superar 60 caracteres.");

        if (string.IsNullOrWhiteSpace(request.SistemaVehicular))
            result.AddError("SistemaVehicular es obligatorio.");
        else if (request.SistemaVehicular.Trim().Length > 30)
            result.AddError("SistemaVehicular no puede superar 30 caracteres.");

        if (request.Descripcion is { Length: > 200 })
            result.AddError("Descripcion no puede superar 200 caracteres.");
        return result;
    }

    public static ValidationResult ValidateTurno(TurnoSaveRequest request)
    {
        var result = ValidationResult.Ok();
        if (string.IsNullOrWhiteSpace(request.NombreTurno))
            result.AddError("NombreTurno es obligatorio.");
        else if (request.NombreTurno.Trim().Length > 30)
            result.AddError("NombreTurno no puede superar 30 caracteres.");

        if (request.MinutosDescanso < 0)
            result.AddError("MinutosDescanso no puede ser negativo.");
        if (request.HoraInicio == request.HoraFin)
            result.AddError("HoraInicio y HoraFin no pueden ser iguales.");
        return result;
    }

    public static ValidationResult ValidateEspecialidadEmpleado(EmpleadoEspecialidadSaveRequest request)
    {
        var result = ValidationResult.Ok();
        if (request.IdEspecialidad <= 0) result.AddError("IdEspecialidad es obligatorio.");
        if (!Niveles.Contains(request.NivelDominio?.Trim().ToLowerInvariant() ?? string.Empty))
            result.AddError("NivelDominio debe ser 'basico', 'intermedio', 'avanzado' o 'experto'.");
        return result;
    }

    public static ValidationResult ValidateCertificacion(CertificacionSaveRequest request)
    {
        var result = ValidationResult.Ok();
        if (string.IsNullOrWhiteSpace(request.NombreCertificacion))
            result.AddError("NombreCertificacion es obligatorio.");
        else if (request.NombreCertificacion.Trim().Length > 100)
            result.AddError("NombreCertificacion no puede superar 100 caracteres.");

        if (string.IsNullOrWhiteSpace(request.EntidadEmisora))
            result.AddError("EntidadEmisora es obligatoria.");
        else if (request.EntidadEmisora.Trim().Length > 100)
            result.AddError("EntidadEmisora no puede superar 100 caracteres.");

        if (request.Folio is { Length: > 40 })
            result.AddError("Folio no puede superar 40 caracteres.");
        if (request.ArchivoUrl is { Length: > 300 })
            result.AddError("ArchivoUrl no puede superar 300 caracteres.");

        if (request.FechaEmision == default)
            result.AddError("FechaEmision es obligatoria.");
        if (request.FechaVencimiento.HasValue && request.FechaVencimiento < request.FechaEmision)
            result.AddError("FechaVencimiento no puede ser anterior a FechaEmision.");
        return result;
    }

    public static ValidationResult ValidateHorario(HorarioEmpleadoSaveRequest request)
    {
        var result = ValidationResult.Ok();
        if (request.IdTurno <= 0) result.AddError("IdTurno es obligatorio.");
        if (request.DiaSemana is < 1 or > 7)
            result.AddError("DiaSemana debe estar entre 1 y 7.");
        if (request.FechaInicioVigencia == default)
            result.AddError("FechaInicioVigencia es obligatoria.");
        if (request.FechaFinVigencia.HasValue && request.FechaFinVigencia < request.FechaInicioVigencia)
            result.AddError("FechaFinVigencia no puede ser anterior a FechaInicioVigencia.");
        return result;
    }

    public static ValidationResult ValidateAsistencia(AsistenciaSaveRequest request)
    {
        var result = ValidationResult.Ok();
        if (request.Fecha == default) result.AddError("Fecha es obligatoria.");
        if (request.MinutosRetardo < 0) result.AddError("MinutosRetardo no puede ser negativo.");
        if (!EstatusAsistencia.Contains(request.Estatus?.Trim().ToLowerInvariant() ?? string.Empty))
            result.AddError("Estatus debe ser 'presente', 'retardo', 'falta', 'justificada' o 'descanso'.");
        if (request.HoraEntrada.HasValue && request.HoraSalida.HasValue &&
            request.HoraSalida < request.HoraEntrada)
            result.AddError("HoraSalida no puede ser anterior a HoraEntrada.");
        if (request.Observaciones is { Length: > 200 })
            result.AddError("Observaciones no puede superar 200 caracteres.");
        return result;
    }

    public static ValidationResult ValidateVacacion(VacacionSaveRequest request)
    {
        var result = ValidationResult.Ok();
        if (!TiposAusencia.Contains(request.TipoAusencia?.Trim().ToLowerInvariant() ?? string.Empty))
            result.AddError("TipoAusencia debe ser 'vacaciones', 'permiso' o 'incapacidad'.");
        if (request.FechaInicio == default) result.AddError("FechaInicio es obligatoria.");
        if (request.FechaFin == default) result.AddError("FechaFin es obligatoria.");
        if (request.FechaFin < request.FechaInicio)
            result.AddError("FechaFin no puede ser anterior a FechaInicio.");
        if (request.DiasHabiles <= 0)
            result.AddError("DiasHabiles debe ser mayor que cero.");
        if (request.Motivo is { Length: > 200 })
            result.AddError("Motivo no puede superar 200 caracteres.");
        return result;
    }

    public static ValidationResult ValidateVacacionEstatus(VacacionEstatusRequest request)
    {
        var result = ValidationResult.Ok();
        var estatus = request.Estatus?.Trim().ToLowerInvariant() ?? string.Empty;
        if (!EstatusVacacion.Contains(estatus))
            result.AddError("Estatus debe ser 'solicitada', 'aprobada', 'rechazada' o 'cancelada'.");
        if (estatus == "aprobada" && request.IdEmpleadoAutoriza is null)
            result.AddError("IdEmpleadoAutoriza es obligatorio para aprobar.");
        return result;
    }
}
