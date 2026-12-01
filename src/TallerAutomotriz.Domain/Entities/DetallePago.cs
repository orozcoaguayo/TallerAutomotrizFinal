using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class DetallePago
{
    public int IdDetallePago { get; set; }

    public int IdPago { get; set; }

    public int IdMetodoPago { get; set; }

    public decimal Monto { get; set; }

    public string? Referencia { get; set; }

    public string? UltimosDigitosTarjeta { get; set; }

    public string? Banco { get; set; }

    public virtual MetodosPago IdMetodoPagoNavigation { get; set; } = null!;

    public virtual Pago IdPagoNavigation { get; set; } = null!;
}
