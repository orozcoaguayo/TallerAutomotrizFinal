using System;
using System.Collections.Generic;

namespace TallerAutomotriz.Domain.Entities;

public partial class HistorialKilometraje
{
    public int IdHistorialKm { get; set; }

    public int IdVehiculo { get; set; }

    public int? IdRecepcion { get; set; }

    public int Kilometraje { get; set; }

    public DateTime FechaLectura { get; set; }

    public string Fuente { get; set; } = null!;

    public virtual Recepcione? IdRecepcionNavigation { get; set; }

    public virtual Vehiculo IdVehiculoNavigation { get; set; } = null!;
}
