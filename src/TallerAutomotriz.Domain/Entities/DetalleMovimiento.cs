using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class DetalleMovimiento
{
    public long IdDetalleMovimiento { get; set; }

    public long IdMovimiento { get; set; }

    public int IdRefaccion { get; set; }

    public int? IdUbicacionOrigen { get; set; }

    public int? IdUbicacionDestino { get; set; }

    public int? IdTarea { get; set; }

    public decimal Cantidad { get; set; }

    public decimal CostoUnitario { get; set; }

    public string? Lote { get; set; }

    public virtual MovimientosInventario IdMovimientoNavigation { get; set; } = null!;

    public virtual Refaccione IdRefaccionNavigation { get; set; } = null!;

    public virtual TareasReparacion? IdTareaNavigation { get; set; }

    public virtual UbicacionesAlmacen? IdUbicacionDestinoNavigation { get; set; }

    public virtual UbicacionesAlmacen? IdUbicacionOrigenNavigation { get; set; }
}
