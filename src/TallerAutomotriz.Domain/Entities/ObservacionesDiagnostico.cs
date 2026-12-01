using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class ObservacionesDiagnostico
{
    public int IdObservacionDiagnostico { get; set; }

    public int IdDiagnostico { get; set; }

    public int IdEmpleado { get; set; }

    public string TipoObservacion { get; set; } = null!;

    public string Texto { get; set; } = null!;

    public bool VisibleCliente { get; set; }

    public DateTime FechaRegistro { get; set; }

    public virtual Diagnostico IdDiagnosticoNavigation { get; set; } = null!;

    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;
}
