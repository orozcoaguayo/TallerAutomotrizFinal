using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class DetalleRecepcionCompra
{
    public int IdDetalleRecepcion { get; set; }

    public int IdRecepcionCompra { get; set; }

    public int IdDetalleOrdenCompra { get; set; }

    public int IdUbicacion { get; set; }

    public decimal CantidadRecibida { get; set; }

    public decimal CantidadRechazada { get; set; }

    public string? Lote { get; set; }

    public DateOnly? FechaCaducidad { get; set; }

    public virtual ICollection<DevolucionesProveedor> DevolucionesProveedors { get; set; } = new List<DevolucionesProveedor>();

    public virtual DetalleOrdenCompra IdDetalleOrdenCompraNavigation { get; set; } = null!;

    public virtual RecepcionesCompra IdRecepcionCompraNavigation { get; set; } = null!;

    public virtual UbicacionesAlmacen IdUbicacionNavigation { get; set; } = null!;
}
