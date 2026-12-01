using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class HistorialReparacion
{
    public int IdHistorialReparacion { get; set; }

    public int IdOrdenServicio { get; set; }

    public int? IdOperacion { get; set; }

    public int IdUsuario { get; set; }

    public string TipoEvento { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public DateTime FechaEvento { get; set; }

    public virtual OperacionesReparacion? IdOperacionNavigation { get; set; }

    public virtual OrdenServicio IdOrdenServicioNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
