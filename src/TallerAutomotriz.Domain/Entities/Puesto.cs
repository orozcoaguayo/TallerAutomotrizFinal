using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class Puesto
{
    public int IdPuesto { get; set; }

    public string NombrePuesto { get; set; } = null!;

    public string Area { get; set; } = null!;

    public decimal SalarioDiarioMinimo { get; set; }

    public decimal SalarioDiarioMaximo { get; set; }

    public bool RequiereCertificacion { get; set; }

    public virtual ICollection<Empleado> Empleados { get; set; } = new List<Empleado>();
}
