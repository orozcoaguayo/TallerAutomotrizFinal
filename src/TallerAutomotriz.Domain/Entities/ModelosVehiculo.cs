using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class ModelosVehiculo
{
    public int IdModelo { get; set; }

    public int IdMarca { get; set; }

    public int IdTipoVehiculo { get; set; }

    public string NombreModelo { get; set; } = null!;

    public short AnioInicio { get; set; }

    public short? AnioFin { get; set; }

    public string TipoCombustible { get; set; } = null!;

    public short? CilindradaCc { get; set; }

    public string Transmision { get; set; } = null!;

    public virtual MarcasVehiculo IdMarcaNavigation { get; set; } = null!;

    public virtual TiposVehiculo IdTipoVehiculoNavigation { get; set; } = null!;

    public virtual ICollection<Vehiculo> Vehiculos { get; set; } = new List<Vehiculo>();
}
