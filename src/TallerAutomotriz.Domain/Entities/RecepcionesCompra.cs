using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class RecepcionesCompra
{
    public int IdRecepcionCompra { get; set; }

    public int IdOrdenCompra { get; set; }

    public int IdEmpleadoRecibe { get; set; }

    public string FolioRemision { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public string? Observaciones { get; set; }

    public DateTime FechaRecepcion { get; set; }

    public virtual ICollection<DetalleRecepcionCompra> DetalleRecepcionCompras { get; set; } = new List<DetalleRecepcionCompra>();

    public virtual Empleado IdEmpleadoRecibeNavigation { get; set; } = null!;

    public virtual OrdenesCompra IdOrdenCompraNavigation { get; set; } = null!;

    public virtual ICollection<MovimientosInventario> MovimientosInventarios { get; set; } = new List<MovimientosInventario>();
}
