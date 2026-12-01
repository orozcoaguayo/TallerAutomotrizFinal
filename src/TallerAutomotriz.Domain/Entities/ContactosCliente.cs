using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class ContactosCliente
{
    public int IdContactoCliente { get; set; }

    public int IdCliente { get; set; }

    public string TipoContacto { get; set; } = null!;

    public string ValorContacto { get; set; } = null!;

    public string? NombreContacto { get; set; }

    public bool EsPrincipal { get; set; }

    public bool AceptaNotificaciones { get; set; }

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual ICollection<RecordatoriosCliente> RecordatoriosClientes { get; set; } = new List<RecordatoriosCliente>();
}
