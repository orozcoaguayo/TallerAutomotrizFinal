using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class Inspeccione
{
    public int IdInspeccion { get; set; }

    public int IdRecepcion { get; set; }

    public int IdEmpleadoInspector { get; set; }

    public DateTime FechaHoraInicio { get; set; }

    public DateTime? FechaHoraFin { get; set; }

    public string Estatus { get; set; } = null!;

    public string? ObservacionesGenerales { get; set; }

    public virtual Empleado IdEmpleadoInspectorNavigation { get; set; } = null!;

    public virtual Recepcione IdRecepcionNavigation { get; set; } = null!;

    public virtual ICollection<InspeccionResultado> InspeccionResultados { get; set; } = new List<InspeccionResultado>();
}
