using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class IntentosAcceso
{
    public long IdIntento { get; set; }

    public int? IdUsuario { get; set; }

    public string NombreUsuarioIntentado { get; set; } = null!;

    public string DireccionIp { get; set; } = null!;

    public string Resultado { get; set; } = null!;

    public DateTime FechaIntento { get; set; }

    public virtual Usuario? IdUsuarioNavigation { get; set; }
}
