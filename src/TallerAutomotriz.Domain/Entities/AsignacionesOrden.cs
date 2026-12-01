using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class AsignacionesOrden
{
    public int IdAsignacionOrden { get; set; }

    public int IdOrdenTrabajo { get; set; }

    public int IdEmpleado { get; set; }

    public string RolAsignacion { get; set; } = null!;

    public DateTime FechaAsignacion { get; set; }

    public DateTime? FechaLiberacion { get; set; }

    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;

    public virtual OrdenesTrabajo IdOrdenTrabajoNavigation { get; set; } = null!;
}
