using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class MetodosPago
{
    public int IdMetodoPago { get; set; }

    public string ClaveMetodo { get; set; } = null!;

    public string NombreMetodo { get; set; } = null!;

    public string ClaveSatFormaPago { get; set; } = null!;

    public bool RequiereReferencia { get; set; }

    public bool AfectaEfectivoCaja { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<DetallePago> DetallePagos { get; set; } = new List<DetallePago>();

    public virtual ICollection<PagosProveedor> PagosProveedors { get; set; } = new List<PagosProveedor>();
}
