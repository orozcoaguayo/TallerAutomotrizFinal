using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class ReservasRefaccione
{
    public int IdReserva { get; set; }

    public int IdOrdenTrabajo { get; set; }

    public int IdAlmacen { get; set; }

    public int IdEmpleadoSolicita { get; set; }

    public DateTime FechaReserva { get; set; }

    public DateTime? FechaVencimiento { get; set; }

    public string Estatus { get; set; } = null!;

    public virtual ICollection<DetalleReserva> DetalleReservas { get; set; } = new List<DetalleReserva>();

    public virtual Almacene IdAlmacenNavigation { get; set; } = null!;

    public virtual Empleado IdEmpleadoSolicitaNavigation { get; set; } = null!;

    public virtual OrdenesTrabajo IdOrdenTrabajoNavigation { get; set; } = null!;
}
