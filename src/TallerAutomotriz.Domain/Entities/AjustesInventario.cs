using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class AjustesInventario
{
    public int IdAjuste { get; set; }

    public int IdAlmacen { get; set; }

    public int IdEmpleadoResponsable { get; set; }

    public int? IdEmpleadoAutoriza { get; set; }

    public string TipoAjuste { get; set; } = null!;

    public string Motivo { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public DateTime FechaAjuste { get; set; }

    public virtual ICollection<DetalleAjuste> DetalleAjustes { get; set; } = new List<DetalleAjuste>();

    public virtual Almacene IdAlmacenNavigation { get; set; } = null!;

    public virtual Empleado? IdEmpleadoAutorizaNavigation { get; set; }

    public virtual Empleado IdEmpleadoResponsableNavigation { get; set; } = null!;

    public virtual ICollection<MovimientosInventario> MovimientosInventarios { get; set; } = new List<MovimientosInventario>();
}
