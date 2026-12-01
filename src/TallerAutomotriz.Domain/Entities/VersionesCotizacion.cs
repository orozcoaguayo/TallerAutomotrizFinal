using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class VersionesCotizacion
{
    public int IdVersionCotizacion { get; set; }

    public int IdCotizacion { get; set; }

    public short NumeroVersion { get; set; }

    public string? MotivoVersion { get; set; }

    public DateTime FechaVersion { get; set; }

    public DateOnly FechaVigencia { get; set; }

    public decimal Subtotal { get; set; }

    public decimal Descuento { get; set; }

    public decimal ImpuestosTotal { get; set; }

    public decimal Total { get; set; }

    public virtual ICollection<AutorizacionesCotizacion> AutorizacionesCotizacions { get; set; } = new List<AutorizacionesCotizacion>();

    public virtual ICollection<DetalleCotizacion> DetalleCotizacions { get; set; } = new List<DetalleCotizacion>();

    public virtual Cotizacione IdCotizacionNavigation { get; set; } = null!;
}
