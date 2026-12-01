using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class TurnosCaja
{
    public int IdTurnoCaja { get; set; }

    public int IdCaja { get; set; }

    public int IdEmpleadoCajero { get; set; }

    public DateTime FechaApertura { get; set; }

    public DateTime? FechaCierre { get; set; }

    public decimal FondoInicial { get; set; }

    public decimal? EfectivoDeclaradoCierre { get; set; }

    public string Estatus { get; set; } = null!;

    public virtual Caja IdCajaNavigation { get; set; } = null!;

    public virtual Empleado IdEmpleadoCajeroNavigation { get; set; } = null!;

    public virtual ICollection<MovimientosCaja> MovimientosCajas { get; set; } = new List<MovimientosCaja>();

    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();
}
