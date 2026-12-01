using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class PagosProveedor
{
    public int IdPagoProveedor { get; set; }

    public int IdFacturaProveedor { get; set; }

    public int IdMetodoPago { get; set; }

    public int IdEmpleadoRegistra { get; set; }

    public decimal Monto { get; set; }

    public string? Referencia { get; set; }

    public string Estatus { get; set; } = null!;

    public DateTime FechaPago { get; set; }

    public virtual Empleado IdEmpleadoRegistraNavigation { get; set; } = null!;

    public virtual FacturasProveedor IdFacturaProveedorNavigation { get; set; } = null!;

    public virtual MetodosPago IdMetodoPagoNavigation { get; set; } = null!;

    public virtual ICollection<MovimientosCaja> MovimientosCajas { get; set; } = new List<MovimientosCaja>();
}
