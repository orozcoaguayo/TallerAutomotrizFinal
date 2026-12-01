using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class Especialidade
{
    public int IdEspecialidad { get; set; }

    public string NombreEspecialidad { get; set; } = null!;

    public string SistemaVehicular { get; set; } = null!;

    public string? Descripcion { get; set; }

    public virtual ICollection<CatalogoServicio> CatalogoServicios { get; set; } = new List<CatalogoServicio>();

    public virtual ICollection<CertificacionesEmpleado> CertificacionesEmpleados { get; set; } = new List<CertificacionesEmpleado>();

    public virtual ICollection<EmpleadoEspecialidad> EmpleadoEspecialidads { get; set; } = new List<EmpleadoEspecialidad>();
}
