using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class PruebasCalidad
{
    public int IdPruebaCalidad { get; set; }

    public int IdOrdenTrabajo { get; set; }

    public int IdEmpleadoCalidad { get; set; }

    public string TipoPrueba { get; set; } = null!;

    public decimal? KilometrosRecorridos { get; set; }

    public string Resultado { get; set; } = null!;

    public bool RequiereRetrabajo { get; set; }

    public string? Observaciones { get; set; }

    public DateTime FechaPrueba { get; set; }

    public virtual Empleado IdEmpleadoCalidadNavigation { get; set; } = null!;

    public virtual OrdenesTrabajo IdOrdenTrabajoNavigation { get; set; } = null!;
}
