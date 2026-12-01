using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class OrdenesTrabajo
{
    public int IdOrdenTrabajo { get; set; }

    public int IdRecepcion { get; set; }

    public int IdEstadoOrden { get; set; }

    public int IdEmpleadoAsesor { get; set; }

    public string FolioOrden { get; set; } = null!;

    public string TipoOrden { get; set; } = null!;

    public string Prioridad { get; set; } = null!;

    public DateTime FechaApertura { get; set; }

    public DateTime? FechaPromesaEntrega { get; set; }

    public DateTime? FechaCierre { get; set; }

    public virtual ICollection<AsignacionesOrden> AsignacionesOrdens { get; set; } = new List<AsignacionesOrden>();

    public virtual ICollection<AutorizacionesCliente> AutorizacionesClientes { get; set; } = new List<AutorizacionesCliente>();

    public virtual ICollection<Cotizacione> Cotizaciones { get; set; } = new List<Cotizacione>();

    public virtual ICollection<Diagnostico> Diagnosticos { get; set; } = new List<Diagnostico>();

    public virtual EncuestasSatisfaccion? EncuestasSatisfaccion { get; set; }

    public virtual ICollection<Evidencia> Evidencia { get; set; } = new List<Evidencia>();

    public virtual ICollection<Factura> Facturas { get; set; } = new List<Factura>();

    public virtual ICollection<Garantia> Garantia { get; set; } = new List<Garantia>();

    public virtual ICollection<HistorialEstadoOrden> HistorialEstadoOrdens { get; set; } = new List<HistorialEstadoOrden>();

    public virtual Empleado IdEmpleadoAsesorNavigation { get; set; } = null!;

    public virtual EstadosOrden IdEstadoOrdenNavigation { get; set; } = null!;

    public virtual Recepcione IdRecepcionNavigation { get; set; } = null!;

    public virtual ICollection<MovimientosInventario> MovimientosInventarios { get; set; } = new List<MovimientosInventario>();

    public virtual ICollection<OrdenServicio> OrdenServicios { get; set; } = new List<OrdenServicio>();

    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();

    public virtual ICollection<PruebasCalidad> PruebasCalidads { get; set; } = new List<PruebasCalidad>();

    public virtual ICollection<ReclamacionesGarantium> ReclamacionesGarantia { get; set; } = new List<ReclamacionesGarantium>();

    public virtual ICollection<RequisicionesRefaccione> RequisicionesRefacciones { get; set; } = new List<RequisicionesRefaccione>();

    public virtual ICollection<ReservasRefaccione> ReservasRefacciones { get; set; } = new List<ReservasRefaccione>();

    public virtual ICollection<SeguimientosCliente> SeguimientosClientes { get; set; } = new List<SeguimientosCliente>();
}
