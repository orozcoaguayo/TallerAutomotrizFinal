using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class TiposVehiculo
{
    public int IdTipoVehiculo { get; set; }

    public string NombreTipo { get; set; } = null!;

    public string? Descripcion { get; set; }

    public decimal FactorComplejidad { get; set; }

    public virtual ICollection<ModelosVehiculo> ModelosVehiculos { get; set; } = new List<ModelosVehiculo>();
}
