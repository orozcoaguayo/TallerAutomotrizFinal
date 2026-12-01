using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class RolPermiso
{
    public int IdRol { get; set; }

    public int IdPermiso { get; set; }

    public DateTime FechaAsignacion { get; set; }

    public virtual Permiso IdPermisoNavigation { get; set; } = null!;

    public virtual Role IdRolNavigation { get; set; } = null!;
}
