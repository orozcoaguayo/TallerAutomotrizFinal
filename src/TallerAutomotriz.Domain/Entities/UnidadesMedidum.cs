using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class UnidadesMedidum
{
    public int IdUnidadMedida { get; set; }

    public string ClaveUnidad { get; set; } = null!;

    public string NombreUnidad { get; set; } = null!;

    public string TipoMagnitud { get; set; } = null!;

    public string? ClaveSat { get; set; }

    public virtual ICollection<DetalleFactura> DetalleFacturas { get; set; } = new List<DetalleFactura>();

    public virtual ICollection<Refaccione> Refacciones { get; set; } = new List<Refaccione>();

    public virtual ICollection<ResultadosPrueba> ResultadosPruebas { get; set; } = new List<ResultadosPrueba>();
}
