using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class Impuesto
{
    public int IdImpuesto { get; set; }

    public string NombreImpuesto { get; set; } = null!;

    public string ClaveSat { get; set; } = null!;

    public string TipoFactor { get; set; } = null!;

    public decimal Tasa { get; set; }

    public string AplicaA { get; set; } = null!;

    public DateOnly VigenteDesde { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<CatalogoServicio> CatalogoServicios { get; set; } = new List<CatalogoServicio>();

    public virtual ICollection<DetalleCotizacion> DetalleCotizacions { get; set; } = new List<DetalleCotizacion>();

    public virtual ICollection<DetalleFactura> DetalleFacturas { get; set; } = new List<DetalleFactura>();

    public virtual ICollection<DetalleOrdenCompra> DetalleOrdenCompras { get; set; } = new List<DetalleOrdenCompra>();

    public virtual ICollection<Refaccione> Refacciones { get; set; } = new List<Refaccione>();
}
