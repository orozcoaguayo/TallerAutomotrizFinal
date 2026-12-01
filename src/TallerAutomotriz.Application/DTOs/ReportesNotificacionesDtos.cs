namespace TallerAutomotriz.Application.DTOs;

public sealed class ReporteOrdenItemDto
{
    public int IdOrdenTrabajo { get; set; }
    public string FolioOrden { get; set; } = string.Empty;
    public DateTime FechaApertura { get; set; }
    public DateTime? FechaCierre { get; set; }
    public string Estado { get; set; } = string.Empty;
    public string TipoOrden { get; set; } = string.Empty;
    public string Prioridad { get; set; } = string.Empty;
    public string Cliente { get; set; } = string.Empty;
    public string VehiculoVin { get; set; } = string.Empty;
    public string Asesor { get; set; } = string.Empty;
    public decimal TotalPagado { get; set; }
}

public sealed class ReporteIngresoItemDto
{
    public int IdPago { get; set; }
    public string FolioRecibo { get; set; } = string.Empty;
    public DateTime FechaPago { get; set; }
    public string Cliente { get; set; } = string.Empty;
    public string FolioOrden { get; set; } = string.Empty;
    public string TipoPago { get; set; } = string.Empty;
    public string Estatus { get; set; } = string.Empty;
    public decimal Monto { get; set; }
}

public sealed class ReporteInventarioItemDto
{
    public int IdRefaccion { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string NombreRefaccion { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public decimal ExistenciaDisponible { get; set; }
    public decimal StockMinimo { get; set; }
    public decimal CostoPromedio { get; set; }
    public decimal ValorInventario { get; set; }
    public bool StockBajo { get; set; }
}

public sealed class HistorialServicioVehiculoDto
{
    public int IdVehiculo { get; set; }
    public string Vin { get; set; } = string.Empty;
    public string? Placas { get; set; }
    public IReadOnlyList<ReporteOrdenItemDto> Ordenes { get; set; } = Array.Empty<ReporteOrdenItemDto>();
}

public sealed class RecordatorioDto
{
    public int IdRecordatorio { get; set; }
    public int IdCliente { get; set; }
    public string NombreCliente { get; set; } = string.Empty;
    public int IdContactoCliente { get; set; }
    public string ValorContacto { get; set; } = string.Empty;
    public string Canal { get; set; } = string.Empty;
    public string Mensaje { get; set; } = string.Empty;
    public string Estatus { get; set; } = string.Empty;
    public DateTime FechaProgramada { get; set; }
    public DateTime? FechaEnvio { get; set; }
}

public sealed class RecordatorioCreateRequest
{
    public int IdCliente { get; set; }
    public int? IdMantenimiento { get; set; }
    public int IdContactoCliente { get; set; }
    public string Canal { get; set; } = "correo";
    public string Mensaje { get; set; } = string.Empty;
    public DateTime FechaProgramada { get; set; }
}

public sealed class RecordatorioEstatusRequest
{
    public string Estatus { get; set; } = string.Empty;
}

public sealed class SeguimientoDto
{
    public int IdSeguimiento { get; set; }
    public int IdCliente { get; set; }
    public string NombreCliente { get; set; } = string.Empty;
    public int IdEmpleado { get; set; }
    public string NombreEmpleado { get; set; } = string.Empty;
    public int? IdOrdenTrabajo { get; set; }
    public string? FolioOrden { get; set; }
    public string TipoSeguimiento { get; set; } = string.Empty;
    public string Canal { get; set; } = string.Empty;
    public string? Resultado { get; set; }
    public string Estatus { get; set; } = string.Empty;
    public DateTime FechaContacto { get; set; }
    public DateOnly? FechaProximoContacto { get; set; }
}

public sealed class SeguimientoCreateRequest
{
    public int IdCliente { get; set; }
    public int IdEmpleado { get; set; }
    public int? IdOrdenTrabajo { get; set; }
    public string TipoSeguimiento { get; set; } = "postservicio";
    public string Canal { get; set; } = "llamada";
    public string? Resultado { get; set; }
    public DateOnly? FechaProximoContacto { get; set; }
}

public sealed class SeguimientoEstatusRequest
{
    public string Estatus { get; set; } = string.Empty;
    public string? Resultado { get; set; }
}
