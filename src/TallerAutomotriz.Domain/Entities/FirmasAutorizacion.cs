using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class FirmasAutorizacion
{
    public int IdFirmaAutorizacion { get; set; }

    public int IdAutorizacionCliente { get; set; }

    public string NombreFirmante { get; set; } = null!;

    public string TipoFirma { get; set; } = null!;

    public byte[]? FirmaImagen { get; set; }

    public string HashDocumento { get; set; } = null!;

    public string? DireccionIp { get; set; }

    public DateTime FechaFirma { get; set; }

    public virtual AutorizacionesCliente IdAutorizacionClienteNavigation { get; set; } = null!;
}
