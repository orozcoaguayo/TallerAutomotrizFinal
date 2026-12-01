using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class MantenimientosProgramado
{
    public int IdMantenimiento { get; set; }

    public int IdVehiculo { get; set; }

    public int IdServicio { get; set; }

    public int? IdCita { get; set; }

    public int? IdOrdenServicio { get; set; }

    public DateOnly? FechaProgramada { get; set; }

    public int? KilometrajeProgramado { get; set; }

    public string Estatus { get; set; } = null!;

    public DateTime FechaGeneracion { get; set; }

    public virtual Cita? IdCitaNavigation { get; set; }

    public virtual OrdenServicio? IdOrdenServicioNavigation { get; set; }

    public virtual CatalogoServicio IdServicioNavigation { get; set; } = null!;

    public virtual Vehiculo IdVehiculoNavigation { get; set; } = null!;

    public virtual ICollection<RecordatoriosCliente> RecordatoriosClientes { get; set; } = new List<RecordatoriosCliente>();
}
