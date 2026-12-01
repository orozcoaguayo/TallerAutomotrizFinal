using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class Asistencia
{
    public int IdAsistencia { get; set; }

    public int IdEmpleado { get; set; }

    public DateOnly Fecha { get; set; }

    public TimeOnly? HoraEntrada { get; set; }

    public TimeOnly? HoraSalida { get; set; }

    public short MinutosRetardo { get; set; }

    public string Estatus { get; set; } = null!;

    public string? Observaciones { get; set; }

    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;
}
