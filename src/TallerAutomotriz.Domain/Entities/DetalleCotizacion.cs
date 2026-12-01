using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class DetalleCotizacion
{
    public int IdDetalleCotizacion { get; set; }

    public int IdVersionCotizacion { get; set; }

    public int? IdServicio { get; set; }

    public int? IdRefaccion { get; set; }

    public int IdImpuesto { get; set; }

    public string? DescripcionConcepto { get; set; }

    public decimal Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal DescuentoPct { get; set; }

    public virtual ICollection<DetalleReserva> DetalleReservas { get; set; } = new List<DetalleReserva>();

    public virtual Impuesto IdImpuestoNavigation { get; set; } = null!;

    public virtual Refaccione? IdRefaccionNavigation { get; set; }

    public virtual CatalogoServicio? IdServicioNavigation { get; set; }

    public virtual VersionesCotizacion IdVersionCotizacionNavigation { get; set; } = null!;

    public virtual ICollection<OrdenServicio> OrdenServicios { get; set; } = new List<OrdenServicio>();
}
