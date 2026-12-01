using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class Vehiculo
{
    public int IdVehiculo { get; set; }

    public int IdModelo { get; set; }

    public string Vin { get; set; } = null!;

    public string? Placas { get; set; }

    public short AnioModelo { get; set; }

    public string Color { get; set; } = null!;

    public string? NumeroMotor { get; set; }

    public DateTime FechaRegistro { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<Cita> Cita { get; set; } = new List<Cita>();

    public virtual ICollection<DocumentosVehiculo> DocumentosVehiculos { get; set; } = new List<DocumentosVehiculo>();

    public virtual ICollection<HistorialKilometraje> HistorialKilometrajes { get; set; } = new List<HistorialKilometraje>();

    public virtual HistorialPropietario? HistorialPropietario { get; set; }

    public virtual ModelosVehiculo IdModeloNavigation { get; set; } = null!;

    public virtual ICollection<MantenimientosProgramado> MantenimientosProgramados { get; set; } = new List<MantenimientosProgramado>();

    public virtual ICollection<Recepcione> Recepciones { get; set; } = new List<Recepcione>();
}
