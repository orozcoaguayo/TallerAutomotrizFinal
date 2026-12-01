using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class Turno
{
    public int IdTurno { get; set; }

    public string NombreTurno { get; set; } = null!;

    public TimeOnly HoraInicio { get; set; }

    public TimeOnly HoraFin { get; set; }

    public short MinutosDescanso { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<HorariosEmpleado> HorariosEmpleados { get; set; } = new List<HorariosEmpleado>();
}
