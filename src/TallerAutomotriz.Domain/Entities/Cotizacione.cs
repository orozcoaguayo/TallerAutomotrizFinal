using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class Cotizacione
{
    public int IdCotizacion { get; set; }

    public int IdOrdenTrabajo { get; set; }

    public int? IdDiagnostico { get; set; }

    public int IdEmpleadoElabora { get; set; }

    public string FolioCotizacion { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public string? Notas { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual Diagnostico? IdDiagnosticoNavigation { get; set; }

    public virtual Empleado IdEmpleadoElaboraNavigation { get; set; } = null!;

    public virtual OrdenesTrabajo IdOrdenTrabajoNavigation { get; set; } = null!;

    public virtual ICollection<VersionesCotizacion> VersionesCotizacions { get; set; } = new List<VersionesCotizacion>();
}
