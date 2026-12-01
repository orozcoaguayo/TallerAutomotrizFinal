using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class Sesione
{
    public long IdSesion { get; set; }

    public int IdUsuario { get; set; }

    public string TokenHash { get; set; } = null!;

    public string DireccionIp { get; set; } = null!;

    public string? AgenteUsuario { get; set; }

    public DateTime FechaInicio { get; set; }

    public DateTime FechaExpiracion { get; set; }

    public DateTime? FechaCierre { get; set; }

    public string? MotivoCierre { get; set; }

    public virtual ICollection<BitacoraAcceso> BitacoraAccesos { get; set; } = new List<BitacoraAcceso>();

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
