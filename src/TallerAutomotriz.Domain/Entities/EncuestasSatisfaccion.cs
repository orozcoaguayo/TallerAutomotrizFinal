using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class EncuestasSatisfaccion
{
    public int IdEncuesta { get; set; }

    public int IdOrdenTrabajo { get; set; }

    public int IdCliente { get; set; }

    public byte? CalificacionGeneral { get; set; }

    public byte? CalificacionAtencion { get; set; }

    public byte? CalificacionCalidad { get; set; }

    public byte? CalificacionTiempo { get; set; }

    public string? Comentarios { get; set; }

    public DateTime FechaEnvio { get; set; }

    public DateTime? FechaRespuesta { get; set; }

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual OrdenesTrabajo IdOrdenTrabajoNavigation { get; set; } = null!;
}
