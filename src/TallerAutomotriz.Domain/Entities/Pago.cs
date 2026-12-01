using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class Pago
{
    public int IdPago { get; set; }

    public int IdCliente { get; set; }

    public int IdOrdenTrabajo { get; set; }

    public int? IdFactura { get; set; }

    public int IdTurnoCaja { get; set; }

    public string FolioRecibo { get; set; } = null!;

    public string TipoPago { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public string? Observaciones { get; set; }

    public DateTime FechaPago { get; set; }

    public virtual ICollection<DetallePago> DetallePagos { get; set; } = new List<DetallePago>();

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual Factura? IdFacturaNavigation { get; set; }

    public virtual OrdenesTrabajo IdOrdenTrabajoNavigation { get; set; } = null!;

    public virtual TurnosCaja IdTurnoCajaNavigation { get; set; } = null!;

    public virtual ICollection<MovimientosCaja> MovimientosCajas { get; set; } = new List<MovimientosCaja>();
}
