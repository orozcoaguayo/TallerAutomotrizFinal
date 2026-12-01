using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class Recepcione
{
    public int IdRecepcion { get; set; }

    public int? IdCita { get; set; }

    public int IdVehiculo { get; set; }

    public int IdCliente { get; set; }

    public int IdEmpleadoRecepciona { get; set; }

    public string FolioRecepcion { get; set; } = null!;

    public DateTime FechaHoraRecepcion { get; set; }

    public string NivelCombustible { get; set; } = null!;

    public string MotivoIngreso { get; set; } = null!;

    public string? ObjetosPersonales { get; set; }

    public string Estatus { get; set; } = null!;

    public virtual ICollection<Evidencia> Evidencia { get; set; } = new List<Evidencia>();

    public virtual ICollection<HistorialKilometraje> HistorialKilometrajes { get; set; } = new List<HistorialKilometraje>();

    public virtual Cita? IdCitaNavigation { get; set; }

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual Empleado IdEmpleadoRecepcionaNavigation { get; set; } = null!;

    public virtual Vehiculo IdVehiculoNavigation { get; set; } = null!;

    public virtual ICollection<Inspeccione> Inspecciones { get; set; } = new List<Inspeccione>();

    public virtual OrdenesTrabajo? OrdenesTrabajo { get; set; }
}
