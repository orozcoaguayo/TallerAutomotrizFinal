namespace TallerAutomotriz.Application.DTOs;

/// <summary>
/// Cotización con columnas reales de <c>cotizaciones</c>. Los importes provienen de la
/// última versión registrada en <c>versiones_cotizacion</c>; no hay totales en la cabecera.
/// </summary>
public sealed class CotizacionResumenDto
{
    public int IdCotizacion { get; set; }
    public int IdOrdenTrabajo { get; set; }
    public string FolioOrden { get; set; } = string.Empty;
    public int? IdDiagnostico { get; set; }
    public int IdEmpleadoElabora { get; set; }
    public string NombreElabora { get; set; } = string.Empty;
    public string FolioCotizacion { get; set; } = string.Empty;
    public string Estatus { get; set; } = string.Empty;
    public string? Notas { get; set; }
    public DateTime FechaCreacion { get; set; }
    public short? UltimaVersion { get; set; }
    public decimal? TotalUltimaVersion { get; set; }
    public DateOnly? VigenciaUltimaVersion { get; set; }
}

public sealed class CotizacionDetalleDto
{
    public CotizacionResumenDto Cotizacion { get; set; } = new();
    public IReadOnlyList<VersionCotizacionDto> Versiones { get; set; } = Array.Empty<VersionCotizacionDto>();
}

public sealed class VersionCotizacionDto
{
    public int IdVersionCotizacion { get; set; }
    public int IdCotizacion { get; set; }
    public short NumeroVersion { get; set; }
    public string? MotivoVersion { get; set; }
    public DateTime FechaVersion { get; set; }
    public DateOnly FechaVigencia { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Descuento { get; set; }
    public decimal ImpuestosTotal { get; set; }
    public decimal Total { get; set; }
    public IReadOnlyList<DetalleCotizacionDto> Detalles { get; set; } = Array.Empty<DetalleCotizacionDto>();
    public IReadOnlyList<AutorizacionCotizacionDto> Autorizaciones { get; set; } =
        Array.Empty<AutorizacionCotizacionDto>();
}

public sealed class DetalleCotizacionDto
{
    public int IdDetalleCotizacion { get; set; }
    public int? IdServicio { get; set; }
    public string? NombreServicio { get; set; }
    public int? IdRefaccion { get; set; }
    public string? NombreRefaccion { get; set; }
    public int IdImpuesto { get; set; }
    public string NombreImpuesto { get; set; } = string.Empty;
    public decimal TasaImpuesto { get; set; }
    public string? DescripcionConcepto { get; set; }
    public decimal Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal DescuentoPct { get; set; }
    public decimal Importe { get; set; }
    public decimal ImporteDescuento { get; set; }
    public decimal ImporteImpuesto { get; set; }
}

public sealed class AutorizacionCotizacionDto
{
    public int IdAutorizacionCotizacion { get; set; }
    public int IdVersionCotizacion { get; set; }
    public int IdAutorizacionCliente { get; set; }
    public string Decision { get; set; } = string.Empty;
    public string? AlcanceAprobado { get; set; }
    public string NombreQuienAutoriza { get; set; } = string.Empty;
    public DateTime FechaDecision { get; set; }
    public string Medio { get; set; } = string.Empty;
    public string EstatusAutorizacion { get; set; } = string.Empty;
    public string? Comentario { get; set; }
}

public sealed class CotizacionSaveRequest
{
    public int IdOrdenTrabajo { get; set; }
    public int? IdDiagnostico { get; set; }
    public int IdEmpleadoElabora { get; set; }
    public string? Notas { get; set; }
}

public sealed class CotizacionEstatusRequest
{
    public string Estatus { get; set; } = string.Empty;
}

public sealed class VersionCotizacionSaveRequest
{
    public string? MotivoVersion { get; set; }
    public DateOnly FechaVigencia { get; set; }
    public IReadOnlyList<DetalleCotizacionSaveRequest> Detalles { get; set; } =
        Array.Empty<DetalleCotizacionSaveRequest>();
}

public sealed class DetalleCotizacionSaveRequest
{
    public int? IdServicio { get; set; }
    public int? IdRefaccion { get; set; }
    public int IdImpuesto { get; set; }
    public string? DescripcionConcepto { get; set; }
    public decimal Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal DescuentoPct { get; set; }
}

public sealed class AutorizacionCotizacionSaveRequest
{
    public string Decision { get; set; } = string.Empty;
    public string? AlcanceAprobado { get; set; }
    public string NombreQuienAutoriza { get; set; } = string.Empty;
    public string Medio { get; set; } = string.Empty;
    public string? Comentario { get; set; }
}
