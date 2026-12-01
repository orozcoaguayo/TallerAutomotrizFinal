using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class Cita
{
    public int IdCita { get; set; }

    public int IdCliente { get; set; }

    public int IdVehiculo { get; set; }

    public int? IdEmpleadoAsesor { get; set; }

    public DateTime FechaHoraProgramada { get; set; }

    public short DuracionEstimadaMin { get; set; }

    public string Canal { get; set; } = null!;

    public string MotivoVisita { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public string? MotivoCancelacion { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual ICollection<CitaServicio> CitaServicios { get; set; } = new List<CitaServicio>();

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual Empleado? IdEmpleadoAsesorNavigation { get; set; }

    public virtual Vehiculo IdVehiculoNavigation { get; set; } = null!;

    public virtual ICollection<MantenimientosProgramado> MantenimientosProgramados { get; set; } = new List<MantenimientosProgramado>();

    public virtual Recepcione? Recepcione { get; set; }
}
