using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class MarcasVehiculo
{
    public int IdMarca { get; set; }

    public string NombreMarca { get; set; } = null!;

    public string? PaisOrigen { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<ModelosVehiculo> ModelosVehiculos { get; set; } = new List<ModelosVehiculo>();
}
