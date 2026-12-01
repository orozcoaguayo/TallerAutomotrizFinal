using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class OrdenesCompra
{
    public int IdOrdenCompra { get; set; }

    public int IdProveedor { get; set; }

    public int? IdRequisicion { get; set; }

    public int IdEmpleadoCompra { get; set; }

    public int IdAlmacenDestino { get; set; }

    public string FolioOc { get; set; } = null!;

    public string CondicionesPago { get; set; } = null!;

    public string Moneda { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public DateTime FechaEmision { get; set; }

    public DateOnly? FechaEntregaEstimada { get; set; }

    public virtual ICollection<DetalleOrdenCompra> DetalleOrdenCompras { get; set; } = new List<DetalleOrdenCompra>();

    public virtual ICollection<FacturasProveedor> FacturasProveedors { get; set; } = new List<FacturasProveedor>();

    public virtual Almacene IdAlmacenDestinoNavigation { get; set; } = null!;

    public virtual Empleado IdEmpleadoCompraNavigation { get; set; } = null!;

    public virtual Proveedore IdProveedorNavigation { get; set; } = null!;

    public virtual RequisicionesRefaccione? IdRequisicionNavigation { get; set; }

    public virtual ICollection<RecepcionesCompra> RecepcionesCompras { get; set; } = new List<RecepcionesCompra>();
}
