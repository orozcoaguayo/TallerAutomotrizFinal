using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class BitacoraAcceso
{
    public long IdBitacoraAcceso { get; set; }

    public int IdUsuario { get; set; }

    public long? IdSesion { get; set; }

    public string Evento { get; set; } = null!;

    public string ModuloAccedido { get; set; } = null!;

    public string DireccionIp { get; set; } = null!;

    public DateTime FechaEvento { get; set; }

    public string? Detalle { get; set; }

    public virtual Sesione? IdSesionNavigation { get; set; }

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
