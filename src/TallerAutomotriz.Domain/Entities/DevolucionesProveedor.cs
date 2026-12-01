using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class DevolucionesProveedor
{
    public int IdDevolucionProveedor { get; set; }

    public int IdDetalleRecepcion { get; set; }

    public int IdEmpleadoRegistra { get; set; }

    public decimal CantidadDevuelta { get; set; }

    public string Motivo { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public string? FolioNotaCredito { get; set; }

    public decimal? MontoCredito { get; set; }

    public DateTime FechaDevolucion { get; set; }

    public virtual DetalleRecepcionCompra IdDetalleRecepcionNavigation { get; set; } = null!;

    public virtual Empleado IdEmpleadoRegistraNavigation { get; set; } = null!;

    public virtual ICollection<MovimientosInventario> MovimientosInventarios { get; set; } = new List<MovimientosInventario>();
}
