using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class Proveedore
{
    public int IdProveedor { get; set; }

    public string RazonSocial { get; set; } = null!;

    public string? NombreComercial { get; set; }

    public string Rfc { get; set; } = null!;

    public string TipoProveedor { get; set; } = null!;

    public short DiasCredito { get; set; }

    public decimal LimiteCredito { get; set; }

    public decimal? Calificacion { get; set; }

    public string? DireccionFiscal { get; set; }

    public string Estatus { get; set; } = null!;

    public DateOnly FechaAlta { get; set; }

    public virtual ICollection<ContactosProveedor> ContactosProveedors { get; set; } = new List<ContactosProveedor>();

    public virtual ICollection<FacturasProveedor> FacturasProveedors { get; set; } = new List<FacturasProveedor>();

    public virtual ICollection<OrdenesCompra> OrdenesCompras { get; set; } = new List<OrdenesCompra>();
}
