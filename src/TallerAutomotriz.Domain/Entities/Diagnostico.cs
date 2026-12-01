using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class Diagnostico
{
    public int IdDiagnostico { get; set; }

    public int IdOrdenTrabajo { get; set; }

    public int IdEmpleadoTecnico { get; set; }

    public DateTime FechaHoraInicio { get; set; }

    public DateTime? FechaHoraFin { get; set; }

    public string SintomaConfirmado { get; set; } = null!;

    public string? Conclusion { get; set; }

    public bool RequiereReparacion { get; set; }

    public string Estatus { get; set; } = null!;

    public virtual ICollection<Cotizacione> Cotizaciones { get; set; } = new List<Cotizacione>();

    public virtual ICollection<DiagnosticoFalla> DiagnosticoFallas { get; set; } = new List<DiagnosticoFalla>();

    public virtual Empleado IdEmpleadoTecnicoNavigation { get; set; } = null!;

    public virtual OrdenesTrabajo IdOrdenTrabajoNavigation { get; set; } = null!;

    public virtual ICollection<ObservacionesDiagnostico> ObservacionesDiagnosticos { get; set; } = new List<ObservacionesDiagnostico>();

    public virtual ICollection<ResultadosPrueba> ResultadosPruebas { get; set; } = new List<ResultadosPrueba>();
}
