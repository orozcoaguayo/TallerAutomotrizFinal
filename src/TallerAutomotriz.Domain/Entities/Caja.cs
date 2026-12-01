using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class Caja
{
    public int IdCaja { get; set; }

    public string ClaveCaja { get; set; } = null!;

    public string NombreCaja { get; set; } = null!;

    public string? UbicacionFisica { get; set; }

    public decimal FondoFijo { get; set; }

    public bool Activa { get; set; }

    public virtual ICollection<TurnosCaja> TurnosCajas { get; set; } = new List<TurnosCaja>();
}
