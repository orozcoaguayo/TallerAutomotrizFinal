using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class RequisicionesRefaccione
{
    public int IdRequisicion { get; set; }

    public int? IdOrdenTrabajo { get; set; }

    public int IdEmpleadoSolicita { get; set; }

    public int? IdEmpleadoAutoriza { get; set; }

    public string FolioRequisicion { get; set; } = null!;

    public string Prioridad { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public string? Justificacion { get; set; }

    public DateTime FechaSolicitud { get; set; }

    public virtual ICollection<DetalleRequisicion> DetalleRequisicions { get; set; } = new List<DetalleRequisicion>();

    public virtual Empleado? IdEmpleadoAutorizaNavigation { get; set; }

    public virtual Empleado IdEmpleadoSolicitaNavigation { get; set; } = null!;

    public virtual OrdenesTrabajo? IdOrdenTrabajoNavigation { get; set; }

    public virtual ICollection<OrdenesCompra> OrdenesCompras { get; set; } = new List<OrdenesCompra>();
}
