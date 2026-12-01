using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class AutorizacionesCliente
{
    public int IdAutorizacionCliente { get; set; }

    public int IdOrdenTrabajo { get; set; }

    public string TipoAutorizacion { get; set; } = null!;

    public string? NombreAutoriza { get; set; }

    public string Medio { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public DateTime FechaSolicitud { get; set; }

    public DateTime? FechaRespuesta { get; set; }

    public string? Comentario { get; set; }

    public virtual AutorizacionesCotizacion? AutorizacionesCotizacion { get; set; }

    public virtual ICollection<FirmasAutorizacion> FirmasAutorizacions { get; set; } = new List<FirmasAutorizacion>();

    public virtual OrdenesTrabajo IdOrdenTrabajoNavigation { get; set; } = null!;
}
