namespace TallerAutomotriz.Application.DTOs;

/// <summary>
/// Orden de trabajo con columnas reales de <c>ordenes_trabajo</c> y datos calculados
/// desde recepciones, estados_orden y empleados. No incluye total/subtotal/IVA: no existen.
/// </summary>
public sealed class OrdenTrabajoDto
{
    public int IdOrdenTrabajo { get; set; }
    public int IdRecepcion { get; set; }
    public string FolioRecepcion { get; set; } = string.Empty;
    public int IdEstadoOrden { get; set; }
    public string ClaveEstado { get; set; } = string.Empty;
    public string NombreEstado { get; set; } = string.Empty;
    public int IdEmpleadoAsesor { get; set; }
    public string NombreAsesor { get; set; } = string.Empty;
    public string FolioOrden { get; set; } = string.Empty;
    public string TipoOrden { get; set; } = string.Empty;
    public string Prioridad { get; set; } = string.Empty;
    public DateTime FechaApertura { get; set; }
    public DateTime? FechaPromesaEntrega { get; set; }
    public DateTime? FechaCierre { get; set; }
    public string NombreCliente { get; set; } = string.Empty;
    public string Vin { get; set; } = string.Empty;
}

public sealed class OrdenDetalleDto
{
    public OrdenTrabajoDto Orden { get; set; } = new();
    public RecepcionDto Recepcion { get; set; } = new();
    public IReadOnlyList<AsignacionOrdenDto> Asignaciones { get; set; } = Array.Empty<AsignacionOrdenDto>();
    public IReadOnlyList<HistorialEstadoOrdenDto> HistorialEstados { get; set; } = Array.Empty<HistorialEstadoOrdenDto>();
}

public sealed class AsignacionOrdenDto
{
    public int IdAsignacionOrden { get; set; }
    public int IdOrdenTrabajo { get; set; }
    public int IdEmpleado { get; set; }
    public string NombreEmpleado { get; set; } = string.Empty;
    public string RolAsignacion { get; set; } = string.Empty;
    public DateTime FechaAsignacion { get; set; }
    public DateTime? FechaLiberacion { get; set; }
}

public sealed class HistorialEstadoOrdenDto
{
    public int IdHistorialEstado { get; set; }
    public int? IdEstadoAnterior { get; set; }
    public string? ClaveEstadoAnterior { get; set; }
    public int IdEstadoNuevo { get; set; }
    public string ClaveEstadoNuevo { get; set; } = string.Empty;
    public int IdUsuario { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public DateTime FechaCambio { get; set; }
    public string? Comentario { get; set; }
}

public sealed class OrdenCreacionRequest
{
    public int IdRecepcion { get; set; }
    public int IdEmpleadoAsesor { get; set; }
    public int IdUsuario { get; set; }
    public string TipoOrden { get; set; } = string.Empty;
    public string Prioridad { get; set; } = string.Empty;
    public DateTime? FechaPromesaEntrega { get; set; }
    public int? IdEstadoOrdenInicial { get; set; }

    /// <summary>Comentario del primer registro en historial_estado_orden.</summary>
    public string? Comentario { get; set; }
}

public sealed class OrdenCambioEstadoRequest
{
    public int IdEstadoOrden { get; set; }
    public int IdUsuario { get; set; }
    public string? Comentario { get; set; }
}

public sealed class OrdenUpdateRequest
{
    public int IdEmpleadoAsesor { get; set; }
    public string TipoOrden { get; set; } = string.Empty;
    public string Prioridad { get; set; } = string.Empty;
    public DateTime? FechaPromesaEntrega { get; set; }
}

public sealed class AsignacionOrdenSaveRequest
{
    public int IdEmpleado { get; set; }
    public string RolAsignacion { get; set; } = string.Empty;
}

public sealed class EstadoOrdenDto
{
    public int IdEstadoOrden { get; set; }
    public string ClaveEstado { get; set; } = string.Empty;
    public string NombreEstado { get; set; } = string.Empty;
    public short OrdenFlujo { get; set; }
    public bool EsFinal { get; set; }
    public string? ColorHex { get; set; }
}

public sealed class EmpleadoCatalogoDto
{
    public int IdEmpleado { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string NumeroEmpleado { get; set; } = string.Empty;
    public string Estatus { get; set; } = string.Empty;
}
