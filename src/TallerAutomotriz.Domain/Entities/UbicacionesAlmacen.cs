using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class UbicacionesAlmacen
{
    public int IdUbicacion { get; set; }

    public int IdAlmacen { get; set; }

    public string CodigoUbicacion { get; set; } = null!;

    public string? Pasillo { get; set; }

    public string? Estante { get; set; }

    public string? Nivel { get; set; }

    public decimal? CapacidadMaxima { get; set; }

    public virtual ICollection<DetalleAjuste> DetalleAjustes { get; set; } = new List<DetalleAjuste>();

    public virtual ICollection<DetalleMovimiento> DetalleMovimientoIdUbicacionDestinoNavigations { get; set; } = new List<DetalleMovimiento>();

    public virtual ICollection<DetalleMovimiento> DetalleMovimientoIdUbicacionOrigenNavigations { get; set; } = new List<DetalleMovimiento>();

    public virtual ICollection<DetalleRecepcionCompra> DetalleRecepcionCompras { get; set; } = new List<DetalleRecepcionCompra>();

    public virtual ICollection<Existencia> Existencia { get; set; } = new List<Existencia>();

    public virtual Almacene IdAlmacenNavigation { get; set; } = null!;
}
