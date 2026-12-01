using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class DetalleRequisicion
{
    public int IdDetalleRequisicion { get; set; }

    public int IdRequisicion { get; set; }

    public int IdRefaccion { get; set; }

    public decimal CantidadSolicitada { get; set; }

    public string? Observaciones { get; set; }

    public virtual ICollection<DetalleOrdenCompra> DetalleOrdenCompras { get; set; } = new List<DetalleOrdenCompra>();

    public virtual Refaccione IdRefaccionNavigation { get; set; } = null!;

    public virtual RequisicionesRefaccione IdRequisicionNavigation { get; set; } = null!;
}
