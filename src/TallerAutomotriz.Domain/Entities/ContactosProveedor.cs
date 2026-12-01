using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class ContactosProveedor
{
    public int IdContactoProveedor { get; set; }

    public int IdProveedor { get; set; }

    public string NombreContacto { get; set; } = null!;

    public string? Puesto { get; set; }

    public string? Telefono { get; set; }

    public string? Correo { get; set; }

    public bool EsPrincipal { get; set; }

    public virtual Proveedore IdProveedorNavigation { get; set; } = null!;
}
