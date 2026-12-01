using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class DetalleOrdenCompra
{
    public int IdDetalleOrdenCompra { get; set; }

    public int IdOrdenCompra { get; set; }

    public int IdRefaccion { get; set; }

    public int? IdDetalleRequisicion { get; set; }

    public int IdImpuesto { get; set; }

    public decimal CantidadOrdenada { get; set; }

    public decimal CostoUnitario { get; set; }

    public decimal DescuentoPct { get; set; }

    public virtual ICollection<DetalleRecepcionCompra> DetalleRecepcionCompras { get; set; } = new List<DetalleRecepcionCompra>();

    public virtual DetalleRequisicion? IdDetalleRequisicionNavigation { get; set; }

    public virtual Impuesto IdImpuestoNavigation { get; set; } = null!;

    public virtual OrdenesCompra IdOrdenCompraNavigation { get; set; } = null!;

    public virtual Refaccione IdRefaccionNavigation { get; set; } = null!;
}
