using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class Almacene
{
    public int IdAlmacen { get; set; }

    public int IdEmpleadoResponsable { get; set; }

    public string ClaveAlmacen { get; set; } = null!;

    public string NombreAlmacen { get; set; } = null!;

    public string TipoAlmacen { get; set; } = null!;

    public string? DireccionFisica { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<AjustesInventario> AjustesInventarios { get; set; } = new List<AjustesInventario>();

    public virtual Empleado IdEmpleadoResponsableNavigation { get; set; } = null!;

    public virtual ICollection<MovimientosInventario> MovimientosInventarioIdAlmacenDestinoNavigations { get; set; } = new List<MovimientosInventario>();

    public virtual ICollection<MovimientosInventario> MovimientosInventarioIdAlmacenOrigenNavigations { get; set; } = new List<MovimientosInventario>();

    public virtual ICollection<OrdenesCompra> OrdenesCompras { get; set; } = new List<OrdenesCompra>();

    public virtual ICollection<ReservasRefaccione> ReservasRefacciones { get; set; } = new List<ReservasRefaccione>();

    public virtual ICollection<UbicacionesAlmacen> UbicacionesAlmacens { get; set; } = new List<UbicacionesAlmacen>();
}
