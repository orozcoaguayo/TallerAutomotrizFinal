using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class AutorizacionesCotizacion
{
    public int IdAutorizacionCotizacion { get; set; }

    public int IdVersionCotizacion { get; set; }

    public int IdAutorizacionCliente { get; set; }

    public string Decision { get; set; } = null!;

    public string? AlcanceAprobado { get; set; }

    public string NombreQuienAutoriza { get; set; } = null!;

    public DateTime FechaDecision { get; set; }

    public virtual AutorizacionesCliente IdAutorizacionClienteNavigation { get; set; } = null!;

    public virtual VersionesCotizacion IdVersionCotizacionNavigation { get; set; } = null!;
}
