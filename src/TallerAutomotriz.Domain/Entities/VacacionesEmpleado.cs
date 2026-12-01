using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class VacacionesEmpleado
{
    public int IdVacacion { get; set; }

    public int IdEmpleado { get; set; }

    public int? IdEmpleadoAutoriza { get; set; }

    public string TipoAusencia { get; set; } = null!;

    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaFin { get; set; }

    public short DiasHabiles { get; set; }

    public string Estatus { get; set; } = null!;

    public string? Motivo { get; set; }

    public DateTime FechaSolicitud { get; set; }

    public virtual Empleado? IdEmpleadoAutorizaNavigation { get; set; }

    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;
}
