namespace TallerAutomotriz.Application.DTOs;

public sealed class CajaDto
{
    public int IdCaja { get; set; }
    public string ClaveCaja { get; set; } = string.Empty;
    public string NombreCaja { get; set; } = string.Empty;
    public string? UbicacionFisica { get; set; }
    public decimal FondoFijo { get; set; }
    public bool Activa { get; set; }
}

public sealed class TurnoCajaDto
{
    public int IdTurnoCaja { get; set; }
    public int IdCaja { get; set; }
    public string NombreCaja { get; set; } = string.Empty;
    public int IdEmpleadoCajero { get; set; }
    public string NombreCajero { get; set; } = string.Empty;
    public DateTime FechaApertura { get; set; }
    public DateTime? FechaCierre { get; set; }
    public decimal FondoInicial { get; set; }
    public decimal? EfectivoDeclaradoCierre { get; set; }
    public decimal TotalIngresos { get; set; }
    public decimal TotalEgresos { get; set; }
    public string Estatus { get; set; } = string.Empty;
}

public sealed class TurnoCajaOpenRequest
{
    public int IdCaja { get; set; }
    public int IdEmpleadoCajero { get; set; }
    public decimal FondoInicial { get; set; }
}

public sealed class TurnoCajaCloseRequest
{
    public decimal EfectivoDeclaradoCierre { get; set; }
    public string Estatus { get; set; } = "cerrado";
}

public sealed class MovimientoCajaDto
{
    public int IdMovimientoCaja { get; set; }
    public int IdTurnoCaja { get; set; }
    public int? IdPago { get; set; }
    public string TipoMovimiento { get; set; } = string.Empty;
    public string Concepto { get; set; } = string.Empty;
    public decimal Monto { get; set; }
    public DateTime FechaMovimiento { get; set; }
}

public sealed class MovimientoCajaCreateRequest
{
    public int IdTurnoCaja { get; set; }
    public string TipoMovimiento { get; set; } = "ingreso";
    public string Concepto { get; set; } = string.Empty;
    public decimal Monto { get; set; }
}

public sealed class MetodoPagoDto
{
    public int IdMetodoPago { get; set; }
    public string ClaveMetodo { get; set; } = string.Empty;
    public string NombreMetodo { get; set; } = string.Empty;
    public string ClaveSatFormaPago { get; set; } = string.Empty;
    public bool RequiereReferencia { get; set; }
    public bool AfectaEfectivoCaja { get; set; }
    public bool Activo { get; set; }
}

public sealed class PagoDto
{
    public int IdPago { get; set; }
    public int IdCliente { get; set; }
    public string NombreCliente { get; set; } = string.Empty;
    public int IdOrdenTrabajo { get; set; }
    public string FolioOrden { get; set; } = string.Empty;
    public int? IdFactura { get; set; }
    public int IdTurnoCaja { get; set; }
    public string FolioRecibo { get; set; } = string.Empty;
    public string TipoPago { get; set; } = string.Empty;
    public string Estatus { get; set; } = string.Empty;
    public string? Observaciones { get; set; }
    public DateTime FechaPago { get; set; }
    public decimal MontoTotal { get; set; }
    public IReadOnlyList<DetallePagoDto> Detalles { get; set; } = Array.Empty<DetallePagoDto>();
}

public sealed class DetallePagoDto
{
    public int IdDetallePago { get; set; }
    public int IdMetodoPago { get; set; }
    public string NombreMetodo { get; set; } = string.Empty;
    public decimal Monto { get; set; }
    public string? Referencia { get; set; }
    public string? UltimosDigitosTarjeta { get; set; }
    public string? Banco { get; set; }
}

public sealed class PagoCreateRequest
{
    public int IdCliente { get; set; }
    public int IdOrdenTrabajo { get; set; }
    public int? IdFactura { get; set; }
    public int IdTurnoCaja { get; set; }
    public string TipoPago { get; set; } = "liquidacion";
    public string? Observaciones { get; set; }
    public List<DetallePagoCreateRequest> Detalles { get; set; } = new();
}

public sealed class DetallePagoCreateRequest
{
    public int IdMetodoPago { get; set; }
    public decimal Monto { get; set; }
    public string? Referencia { get; set; }
    public string? UltimosDigitosTarjeta { get; set; }
    public string? Banco { get; set; }
}

public sealed class FacturaDto
{
    public int IdFactura { get; set; }
    public int IdCliente { get; set; }
    public string NombreCliente { get; set; } = string.Empty;
    public int IdOrdenTrabajo { get; set; }
    public string FolioOrden { get; set; } = string.Empty;
    public int IdEmpleadoEmite { get; set; }
    public string NombreEmpleado { get; set; } = string.Empty;
    public string? UuidCfdi { get; set; }
    public string Serie { get; set; } = string.Empty;
    public int Folio { get; set; }
    public string UsoCfdi { get; set; } = string.Empty;
    public string MetodoPagoSat { get; set; } = string.Empty;
    public string Moneda { get; set; } = string.Empty;
    public decimal Subtotal { get; set; }
    public decimal Descuento { get; set; }
    public decimal ImpuestosTrasladados { get; set; }
    public decimal Total { get; set; }
    public string Estatus { get; set; } = string.Empty;
    public DateTime FechaEmision { get; set; }
    public DateTime? FechaTimbrado { get; set; }
    public IReadOnlyList<DetalleFacturaDto> Detalles { get; set; } = Array.Empty<DetalleFacturaDto>();
}

public sealed class DetalleFacturaDto
{
    public int IdDetalleFactura { get; set; }
    public int? IdServicio { get; set; }
    public int? IdRefaccion { get; set; }
    public int IdUnidadMedida { get; set; }
    public int IdImpuesto { get; set; }
    public string ClaveProdServSat { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public decimal Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Descuento { get; set; }
}

public sealed class FacturaCreateRequest
{
    public int IdCliente { get; set; }
    public int IdOrdenTrabajo { get; set; }
    public int IdEmpleadoEmite { get; set; }
    public string Serie { get; set; } = "A";
    public string UsoCfdi { get; set; } = "G03";
    public string MetodoPagoSat { get; set; } = "PUE";
    public string Moneda { get; set; } = "MXN";
    public List<DetalleFacturaCreateRequest> Detalles { get; set; } = new();
}

public sealed class DetalleFacturaCreateRequest
{
    public int? IdServicio { get; set; }
    public int? IdRefaccion { get; set; }
    public int IdUnidadMedida { get; set; }
    public int IdImpuesto { get; set; }
    public string ClaveProdServSat { get; set; } = "78181500";
    public string Descripcion { get; set; } = string.Empty;
    public decimal Cantidad { get; set; } = 1m;
    public decimal PrecioUnitario { get; set; }
    public decimal Descuento { get; set; }
}

public sealed class FacturaEstatusRequest
{
    public string Estatus { get; set; } = string.Empty;
}
