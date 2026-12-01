using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class CatalogoServicio
{
    public int IdServicio { get; set; }

    public int? IdEspecialidad { get; set; }

    public int IdImpuesto { get; set; }

    public string CodigoServicio { get; set; } = null!;

    public string NombreServicio { get; set; } = null!;

    public string? Descripcion { get; set; }

    public decimal PrecioBase { get; set; }

    public decimal HorasEstandar { get; set; }

    public short GarantiaDias { get; set; }

    public int? PeriodicidadKm { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<ChecklistReparacion> ChecklistReparacions { get; set; } = new List<ChecklistReparacion>();

    public virtual ICollection<CitaServicio> CitaServicios { get; set; } = new List<CitaServicio>();

    public virtual ICollection<DetalleCotizacion> DetalleCotizacions { get; set; } = new List<DetalleCotizacion>();

    public virtual ICollection<DetalleFactura> DetalleFacturas { get; set; } = new List<DetalleFactura>();

    public virtual Especialidade? IdEspecialidadNavigation { get; set; }

    public virtual Impuesto IdImpuestoNavigation { get; set; } = null!;

    public virtual ICollection<MantenimientosProgramado> MantenimientosProgramados { get; set; } = new List<MantenimientosProgramado>();

    public virtual ICollection<OrdenServicio> OrdenServicios { get; set; } = new List<OrdenServicio>();
}
