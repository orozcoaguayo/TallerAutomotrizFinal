using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class BitacoraCambio
{
    public long IdBitacoraCambio { get; set; }

    public int IdUsuario { get; set; }

    public string TablaAfectada { get; set; } = null!;

    public string IdRegistro { get; set; } = null!;

    public string Accion { get; set; } = null!;

    public string? ValoresAnteriores { get; set; }

    public string? ValoresNuevos { get; set; }

    public string? DireccionIp { get; set; }

    public DateTime FechaCambio { get; set; }

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
