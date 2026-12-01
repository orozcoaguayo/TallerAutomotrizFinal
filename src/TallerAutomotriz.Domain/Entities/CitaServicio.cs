using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class CitaServicio
{
    public int IdCita { get; set; }

    public int IdServicio { get; set; }

    public string? Observaciones { get; set; }

    public virtual Cita IdCitaNavigation { get; set; } = null!;

    public virtual CatalogoServicio IdServicioNavigation { get; set; } = null!;
}
