using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class HistorialEstadoOrden
{
    public int IdHistorialEstado { get; set; }

    public int IdOrdenTrabajo { get; set; }

    public int? IdEstadoAnterior { get; set; }

    public int IdEstadoNuevo { get; set; }

    public int IdUsuario { get; set; }

    public DateTime FechaCambio { get; set; }

    public string? Comentario { get; set; }

    public virtual EstadosOrden? IdEstadoAnteriorNavigation { get; set; }

    public virtual EstadosOrden IdEstadoNuevoNavigation { get; set; } = null!;

    public virtual OrdenesTrabajo IdOrdenTrabajoNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
