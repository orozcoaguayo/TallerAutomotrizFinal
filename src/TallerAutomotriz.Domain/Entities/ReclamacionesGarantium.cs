using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class ReclamacionesGarantium
{
    public int IdReclamacion { get; set; }

    public int IdGarantia { get; set; }

    public int? IdOrdenTrabajoAtencion { get; set; }

    public int? IdEmpleadoDictamina { get; set; }

    public string DescripcionProblema { get; set; } = null!;

    public int? KilometrajeReclamo { get; set; }

    public string Dictamen { get; set; } = null!;

    public string? JustificacionDictamen { get; set; }

    public DateTime FechaReclamacion { get; set; }

    public DateTime? FechaResolucion { get; set; }

    public virtual Empleado? IdEmpleadoDictaminaNavigation { get; set; }

    public virtual Garantia IdGarantiaNavigation { get; set; } = null!;

    public virtual OrdenesTrabajo? IdOrdenTrabajoAtencionNavigation { get; set; }

    public virtual ICollection<SeguimientosCliente> SeguimientosClientes { get; set; } = new List<SeguimientosCliente>();
}
