namespace TallerAutomotriz.Application.DTOs;

public sealed class RefaccionDto
{
    public int IdRefaccion { get; set; }
    public int IdCategoriaRefaccion { get; set; }
    public string NombreCategoria { get; set; } = string.Empty;
    public int IdUnidadMedida { get; set; }
    public string ClaveUnidad { get; set; } = string.Empty;
    public int IdImpuesto { get; set; }
    public string NombreImpuesto { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string? NumeroParteFabricante { get; set; }
    public string NombreRefaccion { get; set; } = string.Empty;
    public string? Fabricante { get; set; }
    public decimal CostoPromedio { get; set; }
    public decimal PrecioVenta { get; set; }
    public decimal StockMinimo { get; set; }
    public decimal StockMaximo { get; set; }
    public bool Activo { get; set; }
    public decimal ExistenciaTotal { get; set; }
    public bool StockBajo { get; set; }
}

public sealed class RefaccionSaveRequest
{
    public int IdCategoriaRefaccion { get; set; }
    public int IdUnidadMedida { get; set; }
    public int IdImpuesto { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string? NumeroParteFabricante { get; set; }
    public string NombreRefaccion { get; set; } = string.Empty;
    public string? Fabricante { get; set; }
    public decimal CostoPromedio { get; set; }
    public decimal PrecioVenta { get; set; }
    public decimal StockMinimo { get; set; }
    public decimal StockMaximo { get; set; }
}

public sealed class ExistenciaDto
{
    public int IdExistencia { get; set; }
    public int IdRefaccion { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string NombreRefaccion { get; set; } = string.Empty;
    public int IdUbicacion { get; set; }
    public string CodigoUbicacion { get; set; } = string.Empty;
    public int IdAlmacen { get; set; }
    public string NombreAlmacen { get; set; } = string.Empty;
    public decimal CantidadDisponible { get; set; }
    public decimal CantidadReservada { get; set; }
    public decimal StockMinimo { get; set; }
    public DateTime? FechaUltimoMovimiento { get; set; }
}

public sealed class MovimientoInventarioDto
{
    public long IdMovimiento { get; set; }
    public int? IdAlmacenOrigen { get; set; }
    public string? NombreAlmacenOrigen { get; set; }
    public int? IdAlmacenDestino { get; set; }
    public string? NombreAlmacenDestino { get; set; }
    public int? IdOrdenTrabajo { get; set; }
    public string? FolioOrden { get; set; }
    public int? IdRecepcionCompra { get; set; }
    public int IdEmpleadoResponsable { get; set; }
    public string NombreEmpleado { get; set; } = string.Empty;
    public string TipoMovimiento { get; set; } = string.Empty;
    public DateTime FechaMovimiento { get; set; }
    public string? Observaciones { get; set; }
    public IReadOnlyList<DetalleMovimientoDto> Detalles { get; set; } = Array.Empty<DetalleMovimientoDto>();
}

public sealed class DetalleMovimientoDto
{
    public long IdDetalleMovimiento { get; set; }
    public int IdRefaccion { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string NombreRefaccion { get; set; } = string.Empty;
    public int? IdUbicacionOrigen { get; set; }
    public int? IdUbicacionDestino { get; set; }
    public decimal Cantidad { get; set; }
    public decimal CostoUnitario { get; set; }
    public string? Lote { get; set; }
}

public sealed class MovimientoInventarioCreateRequest
{
    public string TipoMovimiento { get; set; } = string.Empty;
    public int IdEmpleadoResponsable { get; set; }
    public int? IdAlmacenOrigen { get; set; }
    public int? IdAlmacenDestino { get; set; }
    public int? IdOrdenTrabajo { get; set; }
    public string? Observaciones { get; set; }
    public List<DetalleMovimientoCreateRequest> Detalles { get; set; } = new();
}

public sealed class DetalleMovimientoCreateRequest
{
    public int IdRefaccion { get; set; }
    public int? IdUbicacionOrigen { get; set; }
    public int? IdUbicacionDestino { get; set; }
    public int? IdTarea { get; set; }
    public decimal Cantidad { get; set; }
    public decimal CostoUnitario { get; set; }
    public string? Lote { get; set; }
}

public sealed class CategoriaRefaccionDto
{
    public int IdCategoriaRefaccion { get; set; }
    public string NombreCategoria { get; set; } = string.Empty;
}

public sealed class AlmacenDto
{
    public int IdAlmacen { get; set; }
    public string ClaveAlmacen { get; set; } = string.Empty;
    public string NombreAlmacen { get; set; } = string.Empty;
    public string TipoAlmacen { get; set; } = string.Empty;
    public bool Activo { get; set; }
}

public sealed class UbicacionAlmacenDto
{
    public int IdUbicacion { get; set; }
    public int IdAlmacen { get; set; }
    public string NombreAlmacen { get; set; } = string.Empty;
    public string CodigoUbicacion { get; set; } = string.Empty;
}
