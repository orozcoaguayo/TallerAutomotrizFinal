using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class DetalleReserva
{
    public int IdDetalleReserva { get; set; }

    public int IdReserva { get; set; }

    public int IdRefaccion { get; set; }

    public int? IdDetalleCotizacion { get; set; }

    public decimal CantidadReservada { get; set; }

    public decimal CantidadSurtida { get; set; }

    public virtual DetalleCotizacion? IdDetalleCotizacionNavigation { get; set; }

    public virtual Refaccione IdRefaccionNavigation { get; set; } = null!;

    public virtual ReservasRefaccione IdReservaNavigation { get; set; } = null!;
}
