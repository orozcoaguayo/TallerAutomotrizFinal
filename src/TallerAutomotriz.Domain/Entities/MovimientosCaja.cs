using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class MovimientosCaja
{
    public int IdMovimientoCaja { get; set; }

    public int IdTurnoCaja { get; set; }

    public int? IdPago { get; set; }

    public int? IdPagoProveedor { get; set; }

    public string TipoMovimiento { get; set; } = null!;

    public string Concepto { get; set; } = null!;

    public decimal Monto { get; set; }

    public DateTime FechaMovimiento { get; set; }

    public virtual Pago? IdPagoNavigation { get; set; }

    public virtual PagosProveedor? IdPagoProveedorNavigation { get; set; }

    public virtual TurnosCaja IdTurnoCajaNavigation { get; set; } = null!;
}
