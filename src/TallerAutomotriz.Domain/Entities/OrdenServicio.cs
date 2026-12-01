using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class OrdenServicio
{
    public int IdOrdenServicio { get; set; }

    public int IdOrdenTrabajo { get; set; }

    public int IdServicio { get; set; }

    public int? IdDetalleCotizacion { get; set; }

    public decimal Cantidad { get; set; }

    public decimal PrecioAplicado { get; set; }

    public string Estatus { get; set; } = null!;

    public DateTime? FechaInicio { get; set; }

    public DateTime? FechaFin { get; set; }

    public virtual ICollection<ChecklistOrden> ChecklistOrdens { get; set; } = new List<ChecklistOrden>();

    public virtual ICollection<Garantia> Garantia { get; set; } = new List<Garantia>();

    public virtual ICollection<HistorialReparacion> HistorialReparacions { get; set; } = new List<HistorialReparacion>();

    public virtual DetalleCotizacion? IdDetalleCotizacionNavigation { get; set; }

    public virtual OrdenesTrabajo IdOrdenTrabajoNavigation { get; set; } = null!;

    public virtual CatalogoServicio IdServicioNavigation { get; set; } = null!;

    public virtual ICollection<MantenimientosProgramado> MantenimientosProgramados { get; set; } = new List<MantenimientosProgramado>();

    public virtual ICollection<OperacionesReparacion> OperacionesReparacions { get; set; } = new List<OperacionesReparacion>();
}
