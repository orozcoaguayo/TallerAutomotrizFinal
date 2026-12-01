using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class Refaccione
{
    public int IdRefaccion { get; set; }

    public int IdCategoriaRefaccion { get; set; }

    public int IdUnidadMedida { get; set; }

    public int IdImpuesto { get; set; }

    public string Sku { get; set; } = null!;

    public string? NumeroParteFabricante { get; set; }

    public string NombreRefaccion { get; set; } = null!;

    public string? Fabricante { get; set; }

    public decimal CostoPromedio { get; set; }

    public decimal PrecioVenta { get; set; }

    public decimal StockMinimo { get; set; }

    public decimal StockMaximo { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<DetalleAjuste> DetalleAjustes { get; set; } = new List<DetalleAjuste>();

    public virtual ICollection<DetalleCotizacion> DetalleCotizacions { get; set; } = new List<DetalleCotizacion>();

    public virtual ICollection<DetalleFactura> DetalleFacturas { get; set; } = new List<DetalleFactura>();

    public virtual ICollection<DetalleMovimiento> DetalleMovimientos { get; set; } = new List<DetalleMovimiento>();

    public virtual ICollection<DetalleOrdenCompra> DetalleOrdenCompras { get; set; } = new List<DetalleOrdenCompra>();

    public virtual ICollection<DetalleRequisicion> DetalleRequisicions { get; set; } = new List<DetalleRequisicion>();

    public virtual ICollection<DetalleReserva> DetalleReservas { get; set; } = new List<DetalleReserva>();

    public virtual ICollection<Existencia> Existencia { get; set; } = new List<Existencia>();

    public virtual ICollection<Garantia> Garantia { get; set; } = new List<Garantia>();

    public virtual CategoriasRefaccion IdCategoriaRefaccionNavigation { get; set; } = null!;

    public virtual Impuesto IdImpuestoNavigation { get; set; } = null!;

    public virtual UnidadesMedidum IdUnidadMedidaNavigation { get; set; } = null!;
}
