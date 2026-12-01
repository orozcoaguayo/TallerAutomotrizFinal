using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class MovimientosInventario
{
    public long IdMovimiento { get; set; }

    public int? IdAlmacenOrigen { get; set; }

    public int? IdAlmacenDestino { get; set; }

    public int? IdOrdenTrabajo { get; set; }

    public int? IdRecepcionCompra { get; set; }

    public int? IdAjuste { get; set; }

    public int? IdDevolucionProveedor { get; set; }

    public int IdEmpleadoResponsable { get; set; }

    public string TipoMovimiento { get; set; } = null!;

    public DateTime FechaMovimiento { get; set; }

    public string? Observaciones { get; set; }

    public virtual ICollection<DetalleMovimiento> DetalleMovimientos { get; set; } = new List<DetalleMovimiento>();

    public virtual AjustesInventario? IdAjusteNavigation { get; set; }

    public virtual Almacene? IdAlmacenDestinoNavigation { get; set; }

    public virtual Almacene? IdAlmacenOrigenNavigation { get; set; }

    public virtual DevolucionesProveedor? IdDevolucionProveedorNavigation { get; set; }

    public virtual Empleado IdEmpleadoResponsableNavigation { get; set; } = null!;

    public virtual OrdenesTrabajo? IdOrdenTrabajoNavigation { get; set; }

    public virtual RecepcionesCompra? IdRecepcionCompraNavigation { get; set; }
}
