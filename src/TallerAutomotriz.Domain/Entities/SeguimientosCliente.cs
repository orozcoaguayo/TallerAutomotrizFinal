using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class SeguimientosCliente
{
    public int IdSeguimiento { get; set; }

    public int IdCliente { get; set; }

    public int IdEmpleado { get; set; }

    public int? IdOrdenTrabajo { get; set; }

    public int? IdReclamacion { get; set; }

    public string TipoSeguimiento { get; set; } = null!;

    public string Canal { get; set; } = null!;

    public string? Resultado { get; set; }

    public string Estatus { get; set; } = null!;

    public DateTime FechaContacto { get; set; }

    public DateOnly? FechaProximoContacto { get; set; }

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;

    public virtual OrdenesTrabajo? IdOrdenTrabajoNavigation { get; set; }

    public virtual ReclamacionesGarantium? IdReclamacionNavigation { get; set; }
}
