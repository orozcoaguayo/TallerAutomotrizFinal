namespace TallerAutomotriz.Application.DTOs;

public sealed class OrdenServicioDto
{
    public int IdOrdenServicio { get; set; }
    public int IdOrdenTrabajo { get; set; }
    public string FolioOrden { get; set; } = string.Empty;
    public int IdServicio { get; set; }
    public string CodigoServicio { get; set; } = string.Empty;
    public string NombreServicio { get; set; } = string.Empty;
    public int? IdDetalleCotizacion { get; set; }
    public decimal Cantidad { get; set; }
    public decimal PrecioAplicado { get; set; }
    public string Estatus { get; set; } = string.Empty;
    public DateTime? FechaInicio { get; set; }
    public DateTime? FechaFin { get; set; }
    public int TotalOperaciones { get; set; }
}

public sealed class OrdenServicioDetalleDto
{
    public OrdenServicioDto Servicio { get; set; } = new();
    public IReadOnlyList<OperacionReparacionDto> Operaciones { get; set; } = Array.Empty<OperacionReparacionDto>();
    public IReadOnlyList<PruebaCalidadDto> PruebasCalidad { get; set; } = Array.Empty<PruebaCalidadDto>();
    public IReadOnlyList<HistorialReparacionDto> Historial { get; set; } = Array.Empty<HistorialReparacionDto>();
}

public sealed class OperacionReparacionDto
{
    public int IdOperacion { get; set; }
    public int IdOrdenServicio { get; set; }
    public short Secuencia { get; set; }
    public string NombreOperacion { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public decimal HorasEstimadas { get; set; }
    public string Estatus { get; set; } = string.Empty;
    public DateTime? FechaInicio { get; set; }
    public DateTime? FechaFin { get; set; }
    public IReadOnlyList<TareaReparacionDto> Tareas { get; set; } = Array.Empty<TareaReparacionDto>();
}

public sealed class TareaReparacionDto
{
    public int IdTarea { get; set; }
    public int IdOperacion { get; set; }
    public int? IdFalla { get; set; }
    public short Secuencia { get; set; }
    public string DescripcionTarea { get; set; } = string.Empty;
    public decimal HorasEstimadas { get; set; }
    public bool RequiereRefaccion { get; set; }
    public string Estatus { get; set; } = string.Empty;
    public IReadOnlyList<TareaEmpleadoDto> Empleados { get; set; } = Array.Empty<TareaEmpleadoDto>();
}

public sealed class TareaEmpleadoDto
{
    public int IdTareaEmpleado { get; set; }
    public int IdTarea { get; set; }
    public int IdEmpleado { get; set; }
    public string NombreEmpleado { get; set; } = string.Empty;
    public string RolEnTarea { get; set; } = string.Empty;
    public DateTime FechaAsignacion { get; set; }
}

public sealed class PruebaCalidadDto
{
    public int IdPruebaCalidad { get; set; }
    public int IdOrdenTrabajo { get; set; }
    public int IdEmpleadoCalidad { get; set; }
    public string NombreEmpleado { get; set; } = string.Empty;
    public string TipoPrueba { get; set; } = string.Empty;
    public decimal? KilometrosRecorridos { get; set; }
    public string Resultado { get; set; } = string.Empty;
    public bool RequiereRetrabajo { get; set; }
    public string? Observaciones { get; set; }
    public DateTime FechaPrueba { get; set; }
}

public sealed class HistorialReparacionDto
{
    public int IdHistorialReparacion { get; set; }
    public int IdOrdenServicio { get; set; }
    public int? IdOperacion { get; set; }
    public int IdUsuario { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public string TipoEvento { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public DateTime FechaEvento { get; set; }
}

public sealed class OrdenServicioCreateRequest
{
    public int IdOrdenTrabajo { get; set; }
    public int IdServicio { get; set; }
    public int? IdDetalleCotizacion { get; set; }
    public decimal Cantidad { get; set; } = 1m;
    public decimal PrecioAplicado { get; set; }
}

public sealed class ReparacionEstatusRequest
{
    public string Estatus { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
}

public sealed class OperacionReparacionCreateRequest
{
    public short Secuencia { get; set; } = 1;
    public string NombreOperacion { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public decimal HorasEstimadas { get; set; } = 1m;
}

public sealed class TareaReparacionCreateRequest
{
    public int? IdFalla { get; set; }
    public short Secuencia { get; set; } = 1;
    public string DescripcionTarea { get; set; } = string.Empty;
    public decimal HorasEstimadas { get; set; } = 1m;
    public bool RequiereRefaccion { get; set; }
}

public sealed class TareaEmpleadoCreateRequest
{
    public int IdEmpleado { get; set; }
    public string RolEnTarea { get; set; } = "responsable";
}

public sealed class TiempoTrabajoCreateRequest
{
    public string TipoRegistro { get; set; } = "trabajo";
    public DateTime? HoraInicio { get; set; }
    public DateTime? HoraFin { get; set; }
    public string? Observacion { get; set; }
}

public sealed class PruebaCalidadCreateRequest
{
    public int IdEmpleadoCalidad { get; set; }
    public string TipoPrueba { get; set; } = "ruta";
    public decimal? KilometrosRecorridos { get; set; }
    public string Resultado { get; set; } = "aprobada";
    public bool RequiereRetrabajo { get; set; }
    public string? Observaciones { get; set; }
}
