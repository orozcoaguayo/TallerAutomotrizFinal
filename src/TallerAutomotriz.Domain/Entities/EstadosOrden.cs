using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class EstadosOrden
{
    public int IdEstadoOrden { get; set; }

    public string ClaveEstado { get; set; } = null!;

    public string NombreEstado { get; set; } = null!;

    public short OrdenFlujo { get; set; }

    public bool EsFinal { get; set; }

    public string? ColorHex { get; set; }

    public virtual ICollection<HistorialEstadoOrden> HistorialEstadoOrdenIdEstadoAnteriorNavigations { get; set; } = new List<HistorialEstadoOrden>();

    public virtual ICollection<HistorialEstadoOrden> HistorialEstadoOrdenIdEstadoNuevoNavigations { get; set; } = new List<HistorialEstadoOrden>();

    public virtual ICollection<OrdenesTrabajo> OrdenesTrabajos { get; set; } = new List<OrdenesTrabajo>();
}
