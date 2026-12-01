using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class Existencia
{
    public int IdExistencia { get; set; }

    public int IdRefaccion { get; set; }

    public int IdUbicacion { get; set; }

    public decimal CantidadDisponible { get; set; }

    public decimal CantidadReservada { get; set; }

    public DateTime? FechaUltimoMovimiento { get; set; }

    public virtual Refaccione IdRefaccionNavigation { get; set; } = null!;

    public virtual UbicacionesAlmacen IdUbicacionNavigation { get; set; } = null!;
}
