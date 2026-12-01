using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class OperacionesReparacion
{
    public int IdOperacion { get; set; }

    public int IdOrdenServicio { get; set; }

    public short Secuencia { get; set; }

    public string NombreOperacion { get; set; } = null!;

    public string? Descripcion { get; set; }

    public decimal HorasEstimadas { get; set; }

    public string Estatus { get; set; } = null!;

    public DateTime? FechaInicio { get; set; }

    public DateTime? FechaFin { get; set; }

    public virtual ICollection<HistorialReparacion> HistorialReparacions { get; set; } = new List<HistorialReparacion>();

    public virtual OrdenServicio IdOrdenServicioNavigation { get; set; } = null!;

    public virtual ICollection<TareasReparacion> TareasReparacions { get; set; } = new List<TareasReparacion>();
}
