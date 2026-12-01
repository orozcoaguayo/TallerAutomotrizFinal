using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class Permiso
{
    public int IdPermiso { get; set; }

    public string ClavePermiso { get; set; } = null!;

    public string Modulo { get; set; } = null!;

    public string Accion { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<RolPermiso> RolPermisos { get; set; } = new List<RolPermiso>();
}
