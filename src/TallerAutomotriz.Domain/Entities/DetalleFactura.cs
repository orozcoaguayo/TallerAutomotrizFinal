using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class DetalleFactura
{
    public int IdDetalleFactura { get; set; }

    public int IdFactura { get; set; }

    public int? IdServicio { get; set; }

    public int? IdRefaccion { get; set; }

    public int IdUnidadMedida { get; set; }

    public int IdImpuesto { get; set; }

    public string ClaveProdServSat { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public decimal Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal Descuento { get; set; }

    public virtual Factura IdFacturaNavigation { get; set; } = null!;

    public virtual Impuesto IdImpuestoNavigation { get; set; } = null!;

    public virtual Refaccione? IdRefaccionNavigation { get; set; }

    public virtual CatalogoServicio? IdServicioNavigation { get; set; }

    public virtual UnidadesMedidum IdUnidadMedidaNavigation { get; set; } = null!;
}
