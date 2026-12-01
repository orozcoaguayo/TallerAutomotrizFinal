using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class TareaEmpleado
{
    public int IdTareaEmpleado { get; set; }

    public int IdTarea { get; set; }

    public int IdEmpleado { get; set; }

    public string RolEnTarea { get; set; } = null!;

    public DateTime FechaAsignacion { get; set; }

    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;

    public virtual TareasReparacion IdTareaNavigation { get; set; } = null!;

    public virtual ICollection<TiemposTrabajo> TiemposTrabajos { get; set; } = new List<TiemposTrabajo>();
}
