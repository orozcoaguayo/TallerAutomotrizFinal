using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class Empleado
{
    public int IdEmpleado { get; set; }

    public int IdPuesto { get; set; }

    public int? IdEmpleadoJefe { get; set; }

    public string NumeroEmpleado { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string ApellidoPaterno { get; set; } = null!;

    public string? ApellidoMaterno { get; set; }

    public string Curp { get; set; } = null!;

    public string Rfc { get; set; } = null!;

    public string Nss { get; set; } = null!;

    public DateOnly FechaNacimiento { get; set; }

    public DateOnly FechaIngreso { get; set; }

    public DateOnly? FechaBaja { get; set; }

    public decimal SalarioDiario { get; set; }

    public string? CorreoInstitucional { get; set; }

    public string? TelefonoMovil { get; set; }

    public string Estatus { get; set; } = null!;

    public virtual ICollection<AjustesInventario> AjustesInventarioIdEmpleadoAutorizaNavigations { get; set; } = new List<AjustesInventario>();

    public virtual ICollection<AjustesInventario> AjustesInventarioIdEmpleadoResponsableNavigations { get; set; } = new List<AjustesInventario>();

    public virtual ICollection<Almacene> Almacenes { get; set; } = new List<Almacene>();

    public virtual ICollection<AsignacionesOrden> AsignacionesOrdens { get; set; } = new List<AsignacionesOrden>();

    public virtual ICollection<Asistencia> Asistencia { get; set; } = new List<Asistencia>();

    public virtual ICollection<CertificacionesEmpleado> CertificacionesEmpleados { get; set; } = new List<CertificacionesEmpleado>();

    public virtual ICollection<ChecklistOrden> ChecklistOrdens { get; set; } = new List<ChecklistOrden>();

    public virtual ICollection<Cita> Cita { get; set; } = new List<Cita>();

    public virtual ICollection<Cotizacione> Cotizaciones { get; set; } = new List<Cotizacione>();

    public virtual ICollection<DevolucionesProveedor> DevolucionesProveedors { get; set; } = new List<DevolucionesProveedor>();

    public virtual ICollection<Diagnostico> Diagnosticos { get; set; } = new List<Diagnostico>();

    public virtual ICollection<EmpleadoEspecialidad> EmpleadoEspecialidads { get; set; } = new List<EmpleadoEspecialidad>();

    public virtual ICollection<Factura> Facturas { get; set; } = new List<Factura>();

    public virtual ICollection<HorariosEmpleado> HorariosEmpleados { get; set; } = new List<HorariosEmpleado>();

    public virtual Empleado? IdEmpleadoJefeNavigation { get; set; }

    public virtual Puesto IdPuestoNavigation { get; set; } = null!;

    public virtual ICollection<Inspeccione> Inspecciones { get; set; } = new List<Inspeccione>();

    public virtual ICollection<Empleado> InverseIdEmpleadoJefeNavigation { get; set; } = new List<Empleado>();

    public virtual ICollection<MovimientosInventario> MovimientosInventarios { get; set; } = new List<MovimientosInventario>();

    public virtual ICollection<ObservacionesDiagnostico> ObservacionesDiagnosticos { get; set; } = new List<ObservacionesDiagnostico>();

    public virtual ICollection<OrdenesCompra> OrdenesCompras { get; set; } = new List<OrdenesCompra>();

    public virtual ICollection<OrdenesTrabajo> OrdenesTrabajos { get; set; } = new List<OrdenesTrabajo>();

    public virtual ICollection<PagosProveedor> PagosProveedors { get; set; } = new List<PagosProveedor>();

    public virtual ICollection<PruebasCalidad> PruebasCalidads { get; set; } = new List<PruebasCalidad>();

    public virtual ICollection<Recepcione> Recepciones { get; set; } = new List<Recepcione>();

    public virtual ICollection<RecepcionesCompra> RecepcionesCompras { get; set; } = new List<RecepcionesCompra>();

    public virtual ICollection<ReclamacionesGarantium> ReclamacionesGarantia { get; set; } = new List<ReclamacionesGarantium>();

    public virtual ICollection<RequisicionesRefaccione> RequisicionesRefaccioneIdEmpleadoAutorizaNavigations { get; set; } = new List<RequisicionesRefaccione>();

    public virtual ICollection<RequisicionesRefaccione> RequisicionesRefaccioneIdEmpleadoSolicitaNavigations { get; set; } = new List<RequisicionesRefaccione>();

    public virtual ICollection<ReservasRefaccione> ReservasRefacciones { get; set; } = new List<ReservasRefaccione>();

    public virtual ICollection<SeguimientosCliente> SeguimientosClientes { get; set; } = new List<SeguimientosCliente>();

    public virtual ICollection<TareaEmpleado> TareaEmpleados { get; set; } = new List<TareaEmpleado>();

    public virtual ICollection<TurnosCaja> TurnosCajas { get; set; } = new List<TurnosCaja>();

    public virtual Usuario? Usuario { get; set; }

    public virtual ICollection<VacacionesEmpleado> VacacionesEmpleadoIdEmpleadoAutorizaNavigations { get; set; } = new List<VacacionesEmpleado>();

    public virtual ICollection<VacacionesEmpleado> VacacionesEmpleadoIdEmpleadoNavigations { get; set; } = new List<VacacionesEmpleado>();
}
