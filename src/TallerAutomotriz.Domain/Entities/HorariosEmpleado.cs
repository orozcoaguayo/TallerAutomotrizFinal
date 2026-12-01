using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class HorariosEmpleado
{
    public int IdHorarioEmpleado { get; set; }

    public int IdEmpleado { get; set; }

    public int IdTurno { get; set; }

    public byte DiaSemana { get; set; }

    public DateOnly FechaInicioVigencia { get; set; }

    public DateOnly? FechaFinVigencia { get; set; }

    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;

    public virtual Turno IdTurnoNavigation { get; set; } = null!;
}
