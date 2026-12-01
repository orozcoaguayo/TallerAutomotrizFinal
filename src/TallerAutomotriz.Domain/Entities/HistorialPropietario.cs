using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class HistorialPropietario
{
    public int IdHistorialPropietario { get; set; }

    public int IdVehiculo { get; set; }

    public int IdCliente { get; set; }

    public DateOnly FechaInicio { get; set; }

    public DateOnly? FechaFin { get; set; }

    public string MotivoCambio { get; set; } = null!;

    public string? DocumentoAcreditacion { get; set; }

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual Vehiculo IdVehiculoNavigation { get; set; } = null!;
}
