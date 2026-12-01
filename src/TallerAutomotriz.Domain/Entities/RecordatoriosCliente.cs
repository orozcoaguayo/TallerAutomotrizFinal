using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class RecordatoriosCliente
{
    public int IdRecordatorio { get; set; }

    public int IdCliente { get; set; }

    public int? IdMantenimiento { get; set; }

    public int IdContactoCliente { get; set; }

    public string Canal { get; set; } = null!;

    public string Mensaje { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public DateTime FechaProgramada { get; set; }

    public DateTime? FechaEnvio { get; set; }

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual ContactosCliente IdContactoClienteNavigation { get; set; } = null!;

    public virtual MantenimientosProgramado? IdMantenimientoNavigation { get; set; }
}
