namespace TallerAutomotriz.Application.DTOs;

/// <summary>
/// Cita con columnas reales de <c>citas</c>. El fin se calcula porque la tabla
/// guarda <c>fecha_hora_programada</c> y <c>duracion_estimada_min</c>, no una hora de fin.
/// </summary>
public sealed class CitaDto
{
    public int IdCita { get; set; }
    public int IdCliente { get; set; }
    public string NombreCliente { get; set; } = string.Empty;
    public int IdVehiculo { get; set; }
    public string Vin { get; set; } = string.Empty;
    public string? Placas { get; set; }
    public int? IdEmpleadoAsesor { get; set; }
    public string? NombreAsesor { get; set; }
    public DateTime FechaHoraProgramada { get; set; }
    public short DuracionEstimadaMin { get; set; }

    /// <summary>Calculado: fecha_hora_programada + duracion_estimada_min.</summary>
    public DateTime FechaHoraFinCalculada { get; set; }

    public string Canal { get; set; } = string.Empty;
    public string MotivoVisita { get; set; } = string.Empty;
    public string Estatus { get; set; } = string.Empty;
    public string? MotivoCancelacion { get; set; }
    public DateTime FechaCreacion { get; set; }
}

public sealed class CitaDetalleDto
{
    public CitaDto Cita { get; set; } = new();
    public IReadOnlyList<CitaServicioDto> Servicios { get; set; } = Array.Empty<CitaServicioDto>();
    public RecepcionDto? Recepcion { get; set; }
}

public sealed class CitaServicioDto
{
    public int IdCita { get; set; }
    public int IdServicio { get; set; }
    public string CodigoServicio { get; set; } = string.Empty;
    public string NombreServicio { get; set; } = string.Empty;
    public decimal PrecioBase { get; set; }
    public string? Observaciones { get; set; }
}

public sealed class CitaSaveRequest
{
    public int IdCliente { get; set; }
    public int IdVehiculo { get; set; }
    public int? IdEmpleadoAsesor { get; set; }
    public DateTime FechaHoraProgramada { get; set; }
    public short DuracionEstimadaMin { get; set; }
    public string Canal { get; set; } = string.Empty;
    public string MotivoVisita { get; set; } = string.Empty;
    public IReadOnlyList<int>? IdServicios { get; set; }
}

public sealed class CitaCambioEstatusRequest
{
    public string Estatus { get; set; } = string.Empty;
    public string? MotivoCancelacion { get; set; }
}

/// <summary>
/// Disponibilidad del asesor. El conflicto se calcula solo sobre <c>id_empleado_asesor</c>.
/// </summary>
public sealed class DisponibilidadAsesorDto
{
    public int IdEmpleadoAsesor { get; set; }
    public DateTime FechaHoraProgramada { get; set; }
    public short DuracionEstimadaMin { get; set; }
    public bool Disponible { get; set; }
    public IReadOnlyList<CitaDto> Conflictos { get; set; } = Array.Empty<CitaDto>();
}

public sealed class ServicioCatalogoDto
{
    public int IdServicio { get; set; }
    public string CodigoServicio { get; set; } = string.Empty;
    public string NombreServicio { get; set; } = string.Empty;
    public decimal PrecioBase { get; set; }
    public int IdImpuesto { get; set; }
    public string NombreImpuesto { get; set; } = string.Empty;
    public decimal TasaImpuesto { get; set; }
    public bool Activo { get; set; }
}
