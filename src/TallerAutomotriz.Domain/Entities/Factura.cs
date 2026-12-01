using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class Factura
{
    public int IdFactura { get; set; }

    public int IdCliente { get; set; }

    public int IdOrdenTrabajo { get; set; }

    public int IdEmpleadoEmite { get; set; }

    public string? UuidCfdi { get; set; }

    public string Serie { get; set; } = null!;

    public int Folio { get; set; }

    public string UsoCfdi { get; set; } = null!;

    public string MetodoPagoSat { get; set; } = null!;

    public string Moneda { get; set; } = null!;

    public decimal? TipoCambio { get; set; }

    public decimal Subtotal { get; set; }

    public decimal Descuento { get; set; }

    public decimal ImpuestosTrasladados { get; set; }

    public decimal Total { get; set; }

    public string Estatus { get; set; } = null!;

    public DateTime FechaEmision { get; set; }

    public DateTime? FechaTimbrado { get; set; }

    public virtual ICollection<DetalleFactura> DetalleFacturas { get; set; } = new List<DetalleFactura>();

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual Empleado IdEmpleadoEmiteNavigation { get; set; } = null!;

    public virtual OrdenesTrabajo IdOrdenTrabajoNavigation { get; set; } = null!;

    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();
}
