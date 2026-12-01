using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class EmpleadoEspecialidad
{
    public int IdEmpleado { get; set; }

    public int IdEspecialidad { get; set; }

    public string NivelDominio { get; set; } = null!;

    public byte AniosExperiencia { get; set; }

    public DateOnly FechaRegistro { get; set; }

    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;

    public virtual Especialidade IdEspecialidadNavigation { get; set; } = null!;
}
