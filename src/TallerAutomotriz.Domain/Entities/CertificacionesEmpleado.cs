using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class CertificacionesEmpleado
{
    public int IdCertificacion { get; set; }

    public int IdEmpleado { get; set; }

    public int? IdEspecialidad { get; set; }

    public string NombreCertificacion { get; set; } = null!;

    public string EntidadEmisora { get; set; } = null!;

    public string? Folio { get; set; }

    public DateOnly FechaEmision { get; set; }

    public DateOnly? FechaVencimiento { get; set; }

    public string? ArchivoUrl { get; set; }

    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;

    public virtual Especialidade? IdEspecialidadNavigation { get; set; }
}
