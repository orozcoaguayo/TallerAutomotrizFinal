using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class FacturasProveedor
{
    public int IdFacturaProveedor { get; set; }

    public int IdProveedor { get; set; }

    public int? IdOrdenCompra { get; set; }

    public string UuidCfdi { get; set; } = null!;

    public string SerieFolio { get; set; } = null!;

    public DateOnly FechaEmision { get; set; }

    public DateOnly FechaVencimiento { get; set; }

    public decimal Subtotal { get; set; }

    public decimal Impuestos { get; set; }

    public decimal Total { get; set; }

    public string Moneda { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public virtual OrdenesCompra? IdOrdenCompraNavigation { get; set; }

    public virtual Proveedore IdProveedorNavigation { get; set; } = null!;

    public virtual ICollection<PagosProveedor> PagosProveedors { get; set; } = new List<PagosProveedor>();
}
