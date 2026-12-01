using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class DireccionesCliente
{
    public int IdDireccionCliente { get; set; }

    public int IdCliente { get; set; }

    public string TipoDireccion { get; set; } = null!;

    public string Calle { get; set; } = null!;

    public string NumeroExterior { get; set; } = null!;

    public string? NumeroInterior { get; set; }

    public string Colonia { get; set; } = null!;

    public string CodigoPostal { get; set; } = null!;

    public string Municipio { get; set; } = null!;

    public string Estado { get; set; } = null!;

    public bool EsPrincipal { get; set; }

    public virtual Cliente IdClienteNavigation { get; set; } = null!;
}
