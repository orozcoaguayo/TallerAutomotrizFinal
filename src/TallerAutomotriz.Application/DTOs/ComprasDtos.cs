namespace TallerAutomotriz.Application.DTOs;

public sealed class ProveedorDto
{
    public int IdProveedor { get; set; }
    public string RazonSocial { get; set; } = string.Empty;
    public string? NombreComercial { get; set; }
    public string Rfc { get; set; } = string.Empty;
    public string TipoProveedor { get; set; } = string.Empty;
    public short DiasCredito { get; set; }
    public decimal LimiteCredito { get; set; }
    public decimal? Calificacion { get; set; }
    public string? DireccionFiscal { get; set; }
    public string Estatus { get; set; } = string.Empty;
    public DateOnly FechaAlta { get; set; }
    public IReadOnlyList<ContactoProveedorDto> Contactos { get; set; } = Array.Empty<ContactoProveedorDto>();
}

public sealed class ContactoProveedorDto
{
    public int IdContactoProveedor { get; set; }
    public int IdProveedor { get; set; }
    public string NombreContacto { get; set; } = string.Empty;
    public string? Puesto { get; set; }
    public string? Telefono { get; set; }
    public string? Correo { get; set; }
    public bool EsPrincipal { get; set; }
}

public sealed class ProveedorSaveRequest
{
    public string RazonSocial { get; set; } = string.Empty;
    public string? NombreComercial { get; set; }
    public string Rfc { get; set; } = string.Empty;
    public string TipoProveedor { get; set; } = "refacciones";
    public short DiasCredito { get; set; }
    public decimal LimiteCredito { get; set; }
    public decimal? Calificacion { get; set; }
    public string? DireccionFiscal { get; set; }
}

public sealed class ProveedorEstatusRequest
{
    public string Estatus { get; set; } = string.Empty;
}

public sealed class ContactoProveedorSaveRequest
{
    public string NombreContacto { get; set; } = string.Empty;
    public string? Puesto { get; set; }
    public string? Telefono { get; set; }
    public string? Correo { get; set; }
    public bool EsPrincipal { get; set; }
}

public sealed class OrdenCompraDto
{
    public int IdOrdenCompra { get; set; }
    public int IdProveedor { get; set; }
    public string RazonSocialProveedor { get; set; } = string.Empty;
    public int IdEmpleadoCompra { get; set; }
    public string NombreEmpleado { get; set; } = string.Empty;
    public int IdAlmacenDestino { get; set; }
    public string NombreAlmacen { get; set; } = string.Empty;
    public string FolioOc { get; set; } = string.Empty;
    public string CondicionesPago { get; set; } = string.Empty;
    public string Moneda { get; set; } = string.Empty;
    public string Estatus { get; set; } = string.Empty;
    public DateTime FechaEmision { get; set; }
    public DateOnly? FechaEntregaEstimada { get; set; }
    public decimal TotalEstimado { get; set; }
    public IReadOnlyList<DetalleOrdenCompraDto> Detalles { get; set; } = Array.Empty<DetalleOrdenCompraDto>();
}

public sealed class DetalleOrdenCompraDto
{
    public int IdDetalleOrdenCompra { get; set; }
    public int IdRefaccion { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string NombreRefaccion { get; set; } = string.Empty;
    public int IdImpuesto { get; set; }
    public decimal CantidadOrdenada { get; set; }
    public decimal CantidadRecibidaAcumulada { get; set; }
    public decimal CostoUnitario { get; set; }
    public decimal DescuentoPct { get; set; }
}

public sealed class OrdenCompraCreateRequest
{
    public int IdProveedor { get; set; }
    public int IdEmpleadoCompra { get; set; }
    public int IdAlmacenDestino { get; set; }
    public string CondicionesPago { get; set; } = "Contado";
    public string Moneda { get; set; } = "MXN";
    public DateOnly? FechaEntregaEstimada { get; set; }
    public List<DetalleOrdenCompraCreateRequest> Detalles { get; set; } = new();
}

public sealed class DetalleOrdenCompraCreateRequest
{
    public int IdRefaccion { get; set; }
    public int IdImpuesto { get; set; }
    public decimal CantidadOrdenada { get; set; }
    public decimal CostoUnitario { get; set; }
    public decimal DescuentoPct { get; set; }
}

public sealed class OrdenCompraEstatusRequest
{
    public string Estatus { get; set; } = string.Empty;
}

public sealed class RecepcionCompraDto
{
    public int IdRecepcionCompra { get; set; }
    public int IdOrdenCompra { get; set; }
    public string FolioOc { get; set; } = string.Empty;
    public string RazonSocialProveedor { get; set; } = string.Empty;
    public int IdEmpleadoRecibe { get; set; }
    public string NombreEmpleado { get; set; } = string.Empty;
    public string FolioRemision { get; set; } = string.Empty;
    public string Estatus { get; set; } = string.Empty;
    public string? Observaciones { get; set; }
    public DateTime FechaRecepcion { get; set; }
    public IReadOnlyList<DetalleRecepcionCompraDto> Detalles { get; set; } = Array.Empty<DetalleRecepcionCompraDto>();
}

public sealed class DetalleRecepcionCompraDto
{
    public int IdDetalleRecepcion { get; set; }
    public int IdDetalleOrdenCompra { get; set; }
    public int IdRefaccion { get; set; }
    public string NombreRefaccion { get; set; } = string.Empty;
    public int IdUbicacion { get; set; }
    public string CodigoUbicacion { get; set; } = string.Empty;
    public decimal CantidadRecibida { get; set; }
    public decimal CantidadRechazada { get; set; }
    public string? Lote { get; set; }
    public DateOnly? FechaCaducidad { get; set; }
}

public sealed class RecepcionCompraCreateRequest
{
    public int IdOrdenCompra { get; set; }
    public int IdEmpleadoRecibe { get; set; }
    public string FolioRemision { get; set; } = string.Empty;
    public string? Observaciones { get; set; }
    public List<DetalleRecepcionCompraCreateRequest> Detalles { get; set; } = new();
}

public sealed class DetalleRecepcionCompraCreateRequest
{
    public int IdDetalleOrdenCompra { get; set; }
    public int IdUbicacion { get; set; }
    public decimal CantidadRecibida { get; set; }
    public decimal CantidadRechazada { get; set; }
    public string? Lote { get; set; }
    public DateOnly? FechaCaducidad { get; set; }
}
