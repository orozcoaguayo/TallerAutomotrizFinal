namespace TallerAutomotriz.Application.DTOs;

/// <summary>Empleado con columnas reales de <c>empleados</c> y datos calculados de puesto.</summary>
public sealed class EmpleadoDto
{
    public int IdEmpleado { get; set; }
    public int IdPuesto { get; set; }
    public string Puesto { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public int? IdEmpleadoJefe { get; set; }
    public string? NombreJefe { get; set; }
    public string NumeroEmpleado { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string ApellidoPaterno { get; set; } = string.Empty;
    public string? ApellidoMaterno { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Curp { get; set; } = string.Empty;
    public string Rfc { get; set; } = string.Empty;
    public string Nss { get; set; } = string.Empty;
    public DateOnly FechaNacimiento { get; set; }
    public DateOnly FechaIngreso { get; set; }
    public DateOnly? FechaBaja { get; set; }
    public decimal SalarioDiario { get; set; }
    public string? CorreoInstitucional { get; set; }
    public string? TelefonoMovil { get; set; }
    public string Estatus { get; set; } = string.Empty;
}

public sealed class EmpleadoDetalleDto
{
    public EmpleadoDto Empleado { get; set; } = new();
    public IReadOnlyList<EmpleadoEspecialidadDto> Especialidades { get; set; } = Array.Empty<EmpleadoEspecialidadDto>();
    public IReadOnlyList<CertificacionDto> Certificaciones { get; set; } = Array.Empty<CertificacionDto>();
    public IReadOnlyList<HorarioEmpleadoDto> Horarios { get; set; } = Array.Empty<HorarioEmpleadoDto>();
    public IReadOnlyList<AsistenciaDto> Asistencias { get; set; } = Array.Empty<AsistenciaDto>();
    public IReadOnlyList<VacacionDto> Vacaciones { get; set; } = Array.Empty<VacacionDto>();
}

public sealed class EmpleadoSaveRequest
{
    public int IdPuesto { get; set; }
    public int? IdEmpleadoJefe { get; set; }
    public string NumeroEmpleado { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string ApellidoPaterno { get; set; } = string.Empty;
    public string? ApellidoMaterno { get; set; }
    public string Curp { get; set; } = string.Empty;
    public string Rfc { get; set; } = string.Empty;
    public string Nss { get; set; } = string.Empty;
    public DateOnly FechaNacimiento { get; set; }
    public DateOnly FechaIngreso { get; set; }
    public decimal SalarioDiario { get; set; }
    public string? CorreoInstitucional { get; set; }
    public string? TelefonoMovil { get; set; }
    public string Estatus { get; set; } = "activo";
}

public sealed class EmpleadoEstatusRequest
{
    public string Estatus { get; set; } = string.Empty;
    public DateOnly? FechaBaja { get; set; }
}

public sealed class EmpleadoEspecialidadDto
{
    public int IdEmpleado { get; set; }
    public int IdEspecialidad { get; set; }
    public string NombreEspecialidad { get; set; } = string.Empty;
    public string SistemaVehicular { get; set; } = string.Empty;
    public string NivelDominio { get; set; } = string.Empty;
    public byte AniosExperiencia { get; set; }
    public DateOnly FechaRegistro { get; set; }
}

public sealed class EmpleadoEspecialidadSaveRequest
{
    public int IdEspecialidad { get; set; }
    public string NivelDominio { get; set; } = string.Empty;
    public byte AniosExperiencia { get; set; }
}

public sealed class CertificacionDto
{
    public int IdCertificacion { get; set; }
    public int IdEmpleado { get; set; }
    public int? IdEspecialidad { get; set; }
    public string? NombreEspecialidad { get; set; }
    public string NombreCertificacion { get; set; } = string.Empty;
    public string EntidadEmisora { get; set; } = string.Empty;
    public string? Folio { get; set; }
    public DateOnly FechaEmision { get; set; }
    public DateOnly? FechaVencimiento { get; set; }
    public string? ArchivoUrl { get; set; }
}

public sealed class CertificacionSaveRequest
{
    public int? IdEspecialidad { get; set; }
    public string NombreCertificacion { get; set; } = string.Empty;
    public string EntidadEmisora { get; set; } = string.Empty;
    public string? Folio { get; set; }
    public DateOnly FechaEmision { get; set; }
    public DateOnly? FechaVencimiento { get; set; }
    public string? ArchivoUrl { get; set; }
}

public sealed class HorarioEmpleadoDto
{
    public int IdHorarioEmpleado { get; set; }
    public int IdEmpleado { get; set; }
    public int IdTurno { get; set; }
    public string NombreTurno { get; set; } = string.Empty;
    public TimeOnly HoraInicio { get; set; }
    public TimeOnly HoraFin { get; set; }
    public byte DiaSemana { get; set; }
    public DateOnly FechaInicioVigencia { get; set; }
    public DateOnly? FechaFinVigencia { get; set; }
}

public sealed class HorarioEmpleadoSaveRequest
{
    public int IdTurno { get; set; }
    public byte DiaSemana { get; set; }
    public DateOnly FechaInicioVigencia { get; set; }
    public DateOnly? FechaFinVigencia { get; set; }
}

public sealed class AsistenciaDto
{
    public int IdAsistencia { get; set; }
    public int IdEmpleado { get; set; }
    public DateOnly Fecha { get; set; }
    public TimeOnly? HoraEntrada { get; set; }
    public TimeOnly? HoraSalida { get; set; }
    public short MinutosRetardo { get; set; }
    public string Estatus { get; set; } = string.Empty;
    public string? Observaciones { get; set; }
}

public sealed class AsistenciaSaveRequest
{
    public DateOnly Fecha { get; set; }
    public TimeOnly? HoraEntrada { get; set; }
    public TimeOnly? HoraSalida { get; set; }
    public short MinutosRetardo { get; set; }
    public string Estatus { get; set; } = string.Empty;
    public string? Observaciones { get; set; }
}

public sealed class VacacionDto
{
    public int IdVacacion { get; set; }
    public int IdEmpleado { get; set; }
    public int? IdEmpleadoAutoriza { get; set; }
    public string? NombreAutoriza { get; set; }
    public string TipoAusencia { get; set; } = string.Empty;
    public DateOnly FechaInicio { get; set; }
    public DateOnly FechaFin { get; set; }
    public short DiasHabiles { get; set; }
    public string Estatus { get; set; } = string.Empty;
    public string? Motivo { get; set; }
    public DateTime FechaSolicitud { get; set; }
}

public sealed class VacacionSaveRequest
{
    public int? IdEmpleadoAutoriza { get; set; }
    public string TipoAusencia { get; set; } = string.Empty;
    public DateOnly FechaInicio { get; set; }
    public DateOnly FechaFin { get; set; }
    public short DiasHabiles { get; set; }
    public string? Motivo { get; set; }
}

public sealed class VacacionEstatusRequest
{
    public string Estatus { get; set; } = string.Empty;
    public int? IdEmpleadoAutoriza { get; set; }
}

public sealed class PuestoDto
{
    public int IdPuesto { get; set; }
    public string NombrePuesto { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public decimal SalarioDiarioMinimo { get; set; }
    public decimal SalarioDiarioMaximo { get; set; }
    public bool RequiereCertificacion { get; set; }
}

public sealed class PuestoSaveRequest
{
    public string NombrePuesto { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public decimal SalarioDiarioMinimo { get; set; }
    public decimal SalarioDiarioMaximo { get; set; }
    public bool RequiereCertificacion { get; set; }
}

public sealed class EspecialidadDto
{
    public int IdEspecialidad { get; set; }
    public string NombreEspecialidad { get; set; } = string.Empty;
    public string SistemaVehicular { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
}

public sealed class EspecialidadSaveRequest
{
    public string NombreEspecialidad { get; set; } = string.Empty;
    public string SistemaVehicular { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
}

public sealed class TurnoDto
{
    public int IdTurno { get; set; }
    public string NombreTurno { get; set; } = string.Empty;
    public TimeOnly HoraInicio { get; set; }
    public TimeOnly HoraFin { get; set; }
    public short MinutosDescanso { get; set; }
    public bool Activo { get; set; }
}

public sealed class TurnoSaveRequest
{
    public string NombreTurno { get; set; } = string.Empty;
    public TimeOnly HoraInicio { get; set; }
    public TimeOnly HoraFin { get; set; }
    public short MinutosDescanso { get; set; }
    public bool Activo { get; set; } = true;
}
