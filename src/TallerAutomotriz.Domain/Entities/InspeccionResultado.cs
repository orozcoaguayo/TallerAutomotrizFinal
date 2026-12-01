using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class InspeccionResultado
{
    public int IdInspeccionResultado { get; set; }

    public int IdInspeccion { get; set; }

    public int IdInspeccionItem { get; set; }

    public string Condicion { get; set; } = null!;

    public string? Observacion { get; set; }

    public bool RequiereAtencion { get; set; }

    public virtual ICollection<Evidencia> Evidencia { get; set; } = new List<Evidencia>();

    public virtual InspeccionItem IdInspeccionItemNavigation { get; set; } = null!;

    public virtual Inspeccione IdInspeccionNavigation { get; set; } = null!;
}
