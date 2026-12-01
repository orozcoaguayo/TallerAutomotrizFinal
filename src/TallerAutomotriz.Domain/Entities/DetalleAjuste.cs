using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class DetalleAjuste
{
    public int IdDetalleAjuste { get; set; }

    public int IdAjuste { get; set; }

    public int IdRefaccion { get; set; }

    public int IdUbicacion { get; set; }

    public decimal CantidadSistema { get; set; }

    public decimal CantidadFisica { get; set; }

    public decimal CostoUnitario { get; set; }

    public virtual AjustesInventario IdAjusteNavigation { get; set; } = null!;

    public virtual Refaccione IdRefaccionNavigation { get; set; } = null!;

    public virtual UbicacionesAlmacen IdUbicacionNavigation { get; set; } = null!;
}
